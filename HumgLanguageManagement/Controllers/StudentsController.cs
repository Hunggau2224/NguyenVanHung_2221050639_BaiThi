using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class StudentsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? studyProgramId, int? cohort)
    {
        var query = db.Students.Include(x => x.StudyProgram).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.StudentCode.Contains(term) || x.FullName.Contains(term));
        }
        if (studyProgramId.HasValue)
            query = query.Where(x => x.StudyProgramId == studyProgramId.Value);
        if (cohort.HasValue)
            query = query.Where(x => x.Cohort == cohort.Value);

        ViewBag.Search = search;
        ViewBag.Cohort = cohort;
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", studyProgramId);
        return View(await query.OrderBy(x => x.StudentCode).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateSelects();
        return View(new Student());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        Normalize(student);
        await ValidateStudent(student);
        if (ModelState.IsValid)
        {
            db.Students.Add(student);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateSelects();
        return View(student);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student == null) return NotFound();
        await PopulateSelects();
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return NotFound();
        Normalize(student);
        await ValidateStudent(student);
        if (ModelState.IsValid)
        {
            var existing = await db.Students.FindAsync(id);
            if (existing == null) return NotFound();
            existing.StudentCode = student.StudentCode;
            existing.FullName = student.FullName;
            existing.Email = student.Email;
            existing.Cohort = student.Cohort;
            existing.StudyProgramId = student.StudyProgramId;
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateSelects();
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student != null)
        {
            var resultCount = await db.ExamResults.CountAsync(x => x.StudentId == id);
            db.Students.Remove(student);
            await db.SaveChangesAsync();
            TempData["Success"] = resultCount > 0
                ? $"Đã xóa sinh viên {student.StudentCode}. {resultCount} kết quả thi liên quan đã bị xóa theo CASCADE."
                : $"Đã xóa sinh viên {student.StudentCode}.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelects()
    {
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    }

    private static void Normalize(Student student)
    {
        student.StudentCode = student.StudentCode?.Trim().ToUpperInvariant() ?? string.Empty;
        student.FullName = student.FullName?.Trim() ?? string.Empty;
        student.Email = string.IsNullOrWhiteSpace(student.Email) ? null : student.Email.Trim();
    }

    private async Task ValidateStudent(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.StudentCode))
            ModelState.AddModelError(nameof(student.StudentCode), "Vui lòng nhập mã sinh viên.");
        if (string.IsNullOrWhiteSpace(student.FullName))
            ModelState.AddModelError(nameof(student.FullName), "Vui lòng nhập họ tên.");
        if (student.Cohort <= 0)
            ModelState.AddModelError(nameof(student.Cohort), "Khóa học phải lớn hơn 0.");
        if (!await db.StudyPrograms.AnyAsync(x => x.Id == student.StudyProgramId))
            ModelState.AddModelError(nameof(student.StudyProgramId), "Vui lòng chọn ngành hợp lệ.");
        if (!string.IsNullOrWhiteSpace(student.StudentCode) &&
            await db.Students.AnyAsync(x => x.Id != student.Id && x.StudentCode.ToUpper() == student.StudentCode))
            ModelState.AddModelError(nameof(student.StudentCode), "Mã sinh viên đã tồn tại.");
        if (!string.IsNullOrWhiteSpace(student.Email) &&
            (!student.Email.Contains('@') || !student.Email.Contains('.')))
            ModelState.AddModelError(nameof(student.Email), "Email không đúng định dạng.");
    }
}

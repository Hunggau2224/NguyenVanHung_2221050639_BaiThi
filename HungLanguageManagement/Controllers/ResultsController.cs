using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class ResultsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? certificateTypeId)
    {
        var query = db.ExamResults
            .Include(x => x.Student).ThenInclude(x => x!.StudyProgram)
            .Include(x => x.CertificateType)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Student!.StudentCode.Contains(search) || x.Student.FullName.Contains(search));
        if (certificateTypeId.HasValue)
            query = query.Where(x => x.CertificateTypeId == certificateTypeId);

        var results = await query.OrderByDescending(x => x.ExamDate).ToListAsync();
        var rows = new List<ResultRow>();
        var passed = 0;
        foreach (var result in results)
        {
            var standard = await db.OutputStandards
                .Where(x => x.StudyProgramId == result.Student!.StudyProgramId
                    && x.CertificateTypeId == result.CertificateTypeId
                    && (x.Cohort == null || x.Cohort == result.Student.Cohort))
                .OrderByDescending(x => x.Cohort)
                .FirstOrDefaultAsync();
            var isPassed = standard != null && result.TotalScore >= standard.RequiredScore;
            if (isPassed) passed++;
            rows.Add(new ResultRow
            {
                Result = result,
                Standard = standard?.RequiredScore,
                Status = standard == null ? "Chưa có chuẩn" : isPassed ? "Đạt" : "Chưa đạt"
            });
        }

        ViewBag.Search = search;
        ViewBag.CertificateTypeId = certificateTypeId;
        ViewBag.CertificateTypes = new SelectList(await db.CertificateTypes.ToListAsync(), "Id", "Name", certificateTypeId);
        ViewBag.Total = results.Count;
        ViewBag.Passed = passed;
        ViewBag.Rate = results.Count == 0 ? 0 : Math.Round(passed * 100.0 / results.Count, 1);
        return View(rows);
    }

    public async Task<IActionResult> Create()
    {
        await PopulateSelects();
        return View(new ExamResult { ExamDate = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExamResult result)
    {
        if (ModelState.IsValid)
        {
            db.ExamResults.Add(result);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateSelects();
        return View(result);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        if (result == null) return NotFound();
        await PopulateSelects();
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ExamResult result)
    {
        if (id != result.Id) return NotFound();
        if (ModelState.IsValid)
        {
            db.Update(result);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateSelects();
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await db.ExamResults.FindAsync(id);
        if (result != null)
        {
            db.ExamResults.Remove(result);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelects()
    {
        ViewBag.StudentId = new SelectList(await db.Students.OrderBy(x => x.FullName).ToListAsync(), "Id", "FullName");
        ViewBag.CertificateTypeId = new SelectList(await db.CertificateTypes.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    }
}

using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class StandardsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(int? studyProgramId, int? certificateTypeId, int? cohort)
    {
        var query = db.OutputStandards
            .Include(x => x.StudyProgram)
            .Include(x => x.CertificateType)
            .AsQueryable();

        if (studyProgramId.HasValue)
            query = query.Where(x => x.StudyProgramId == studyProgramId.Value);
        if (certificateTypeId.HasValue)
            query = query.Where(x => x.CertificateTypeId == certificateTypeId.Value);
        if (cohort.HasValue)
            query = query.Where(x => x.Cohort == cohort.Value);

        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", studyProgramId);
        ViewBag.CertificateTypeId = new SelectList(await db.CertificateTypes.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", certificateTypeId);
        ViewBag.Cohort = cohort;

        return View(await query.OrderBy(x => x.StudyProgram!.Name)
            .ThenBy(x => x.CertificateType!.Name)
            .ThenBy(x => x.Cohort)
            .ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        await PopulateSelects();
        return View(new OutputStandard());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OutputStandard standard)
    {
        await ValidateStandard(standard);
        if (ModelState.IsValid)
        {
            db.OutputStandards.Add(standard);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateSelects();
        return View(standard);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var standard = await db.OutputStandards.FindAsync(id);
        if (standard == null) return NotFound();
        await PopulateSelects();
        return View(standard);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OutputStandard standard)
    {
        if (id != standard.Id) return NotFound();
        await ValidateStandard(standard);
        if (ModelState.IsValid)
        {
            db.Update(standard);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        await PopulateSelects();
        return View(standard);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var standard = await db.OutputStandards.FindAsync(id);
        if (standard != null)
        {
            db.OutputStandards.Remove(standard);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateSelects()
    {
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.ToListAsync(), "Id", "Name");
        ViewBag.CertificateTypeId = new SelectList(await db.CertificateTypes.ToListAsync(), "Id", "Name");
    }

    private async Task ValidateStandard(OutputStandard standard)
    {
        var certificate = await db.CertificateTypes.FindAsync(standard.CertificateTypeId);
        if (certificate == null)
        {
            ModelState.AddModelError(nameof(standard.CertificateTypeId), "Vui lòng chọn chứng chỉ hợp lệ.");
            return;
        }

        if (standard.RequiredScore <= 0)
            ModelState.AddModelError(nameof(standard.RequiredScore), "Điểm chuẩn phải lớn hơn 0.");
        else if (standard.RequiredScore > certificate.MaxScore)
            ModelState.AddModelError(nameof(standard.RequiredScore), $"Điểm chuẩn không được vượt quá thang điểm tối đa ({certificate.MaxScore}) của chứng chỉ.");

        if (!await db.StudyPrograms.AnyAsync(x => x.Id == standard.StudyProgramId))
            ModelState.AddModelError(nameof(standard.StudyProgramId), "Vui lòng chọn ngành hợp lệ.");

        var duplicateExists = await db.OutputStandards.AnyAsync(x =>
            x.Id != standard.Id &&
            x.StudyProgramId == standard.StudyProgramId &&
            x.CertificateTypeId == standard.CertificateTypeId &&
            x.Cohort == standard.Cohort);

        if (duplicateExists)
            ModelState.AddModelError(string.Empty, "Đã tồn tại chuẩn đầu ra cho ngành, chứng chỉ và khóa này.");
    }
}

using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class ResultsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, int? certificateTypeId, DateTime? fromDate, DateTime? toDate, string? status)
    {
        var query = db.ExamResults
            .Include(x => x.Student).ThenInclude(x => x!.StudyProgram)
            .Include(x => x.CertificateType)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Student!.StudentCode.Contains(search) || x.Student.FullName.Contains(search));
        if (certificateTypeId.HasValue)
            query = query.Where(x => x.CertificateTypeId == certificateTypeId);
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
        {
            ViewBag.DateRangeError = "Ngày bắt đầu không được lớn hơn ngày kết thúc.";
        }
        else
        {
            if (fromDate.HasValue)
                query = query.Where(x => x.ExamDate >= fromDate.Value);
            if (toDate.HasValue)
                query = query.Where(x => x.ExamDate <= toDate.Value);
        }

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
        if (!string.IsNullOrWhiteSpace(status))
            rows = rows.Where(x => x.Status == status).ToList();
        passed = rows.Count(x => x.Status == "Đạt");
        var failed = rows.Count(x => x.Status == "Chưa đạt");
        var noStandard = rows.Count(x => x.Status == "Chưa có chuẩn");
        var comparable = passed + failed;

        var certificateStatistics = rows
            .GroupBy(x => x.Result.CertificateType?.Name ?? "Không xác định")
            .Select(group =>
            {
                var certificatePassed = group.Count(x => x.Status == "Đạt");
                var certificateFailed = group.Count(x => x.Status == "Chưa đạt");
                var certificateComparable = certificatePassed + certificateFailed;
                return new CertificateStatistic
                {
                    CertificateName = group.Key,
                    Total = group.Count(),
                    Passed = certificatePassed,
                    Failed = certificateFailed,
                    NoStandard = group.Count(x => x.Status == "Chưa có chuẩn"),
                    Rate = certificateComparable == 0 ? 0 : Math.Round(certificatePassed * 100.0 / certificateComparable, 1)
                };
            })
            .OrderBy(x => x.CertificateName)
            .ToList();

        ViewBag.Search = search;
        ViewBag.CertificateTypeId = certificateTypeId;
        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.CertificateTypes = new SelectList(await db.CertificateTypes.ToListAsync(), "Id", "Name", certificateTypeId);
        ViewBag.Statuses = new[] { "Đạt", "Chưa đạt", "Chưa có chuẩn" };
        ViewBag.Total = rows.Count;
        ViewBag.Passed = passed;
        ViewBag.Failed = failed;
        ViewBag.NoStandard = noStandard;
        ViewBag.Rate = comparable == 0 ? 0 : Math.Round(passed * 100.0 / comparable, 1);
        ViewBag.CertificateStatistics = certificateStatistics;
        return View(rows);
    }

    public async Task<IActionResult> Details(int id)
    {
        var result = await db.ExamResults
            .Include(x => x.Student).ThenInclude(x => x!.StudyProgram)
            .Include(x => x.CertificateType)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (result == null) return NotFound();

        var standard = await db.OutputStandards
            .Where(x => x.StudyProgramId == result.Student!.StudyProgramId
                && x.CertificateTypeId == result.CertificateTypeId
                && (x.Cohort == null || x.Cohort == result.Student.Cohort))
            .OrderByDescending(x => x.Cohort)
            .FirstOrDefaultAsync();

        ViewBag.Standard = standard?.RequiredScore;
        ViewBag.Status = standard == null
            ? "Chưa có chuẩn"
            : result.TotalScore >= standard.RequiredScore ? "Đạt" : "Chưa đạt";
        return View(result);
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
        await ValidateResult(result);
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
        await ValidateResult(result);
        if (ModelState.IsValid)
        {
            var existing = await db.ExamResults.FindAsync(id);
            if (existing == null) return NotFound();
            existing.StudentId = result.StudentId;
            existing.CertificateTypeId = result.CertificateTypeId;
            existing.ComponentScore1 = result.ComponentScore1;
            existing.ComponentScore2 = result.ComponentScore2;
            existing.TotalScore = result.TotalScore;
            existing.ExamDate = result.ExamDate;
            existing.IssuingUnit = result.IssuingUnit;
            existing.ExamSession = result.ExamSession;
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

    private async Task ValidateResult(ExamResult result)
    {
        if (!await db.Students.AnyAsync(x => x.Id == result.StudentId))
            ModelState.AddModelError(nameof(result.StudentId), "Vui lòng chọn sinh viên hợp lệ.");

        var certificate = await db.CertificateTypes.FindAsync(result.CertificateTypeId);
        if (certificate == null)
        {
            ModelState.AddModelError(nameof(result.CertificateTypeId), "Vui lòng chọn chứng chỉ hợp lệ.");
            return;
        }

        var scores = new[]
        {
            (nameof(result.ComponentScore1), result.ComponentScore1),
            (nameof(result.ComponentScore2), result.ComponentScore2),
            (nameof(result.TotalScore), result.TotalScore)
        };
        foreach (var (name, score) in scores)
        {
            if (score < 0)
                ModelState.AddModelError(name, "Điểm không được âm.");
            else if (score > certificate.MaxScore)
                ModelState.AddModelError(name, $"Điểm không được vượt quá thang điểm tối đa ({certificate.MaxScore}) của chứng chỉ.");
        }

        if (result.ExamDate == default)
            ModelState.AddModelError(nameof(result.ExamDate), "Vui lòng nhập ngày thi.");
        else if (result.ExamDate.Date > DateTime.Today)
            ModelState.AddModelError(nameof(result.ExamDate), "Ngày thi không được lớn hơn ngày hiện tại.");
    }
}

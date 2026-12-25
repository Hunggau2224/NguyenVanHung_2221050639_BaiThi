using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class CertificatesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search)
    {
        var query = db.CertificateTypes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x => x.Code.Contains(term) || x.Name.Contains(term));
        }

        ViewBag.Search = search;
        return View(await query.OrderBy(x => x.Name).ToListAsync());
    }

    public IActionResult Create() => View(new CertificateType());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CertificateType certificate)
    {
        Normalize(certificate);
        await ValidateCertificate(certificate);
        if (ModelState.IsValid)
        {
            db.CertificateTypes.Add(certificate);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(certificate);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var certificate = await db.CertificateTypes.FindAsync(id);
        if (certificate == null) return NotFound();
        return View(certificate);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CertificateType certificate)
    {
        if (id != certificate.Id) return NotFound();
        Normalize(certificate);
        await ValidateCertificate(certificate);
        if (ModelState.IsValid)
        {
            var existing = await db.CertificateTypes.FindAsync(id);
            if (existing == null) return NotFound();
            existing.Code = certificate.Code;
            existing.Name = certificate.Name;
            existing.MaxScore = certificate.MaxScore;
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(certificate);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var certificate = await db.CertificateTypes.FindAsync(id);
        if (certificate == null) return RedirectToAction(nameof(Index));

        var resultCount = await db.ExamResults.CountAsync(x => x.CertificateTypeId == id);
        if (resultCount > 0)
        {
            TempData["Error"] = $"Không thể xóa {certificate.Code} vì đang có {resultCount} kết quả thi sử dụng chứng chỉ này.";
            return RedirectToAction(nameof(Index));
        }

        var standardCount = await db.OutputStandards.CountAsync(x => x.CertificateTypeId == id);
        db.CertificateTypes.Remove(certificate);
        try
        {
            await db.SaveChangesAsync();
            TempData["Success"] = standardCount > 0
                ? $"Đã xóa {certificate.Code}. {standardCount} chuẩn đầu ra liên quan cũng đã bị xóa theo dữ liệu quan hệ hiện tại."
                : $"Đã xóa chứng chỉ {certificate.Code}.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Không thể xóa chứng chỉ do dữ liệu liên quan.";
        }
        return RedirectToAction(nameof(Index));
    }

    private static void Normalize(CertificateType certificate)
    {
        certificate.Code = certificate.Code?.Trim().ToUpperInvariant() ?? string.Empty;
        certificate.Name = certificate.Name?.Trim() ?? string.Empty;
    }

    private async Task ValidateCertificate(CertificateType certificate)
    {
        if (string.IsNullOrWhiteSpace(certificate.Code))
            ModelState.AddModelError(nameof(certificate.Code), "Vui lòng nhập mã chứng chỉ.");
        if (string.IsNullOrWhiteSpace(certificate.Name))
            ModelState.AddModelError(nameof(certificate.Name), "Vui lòng nhập tên chứng chỉ.");
        if (certificate.MaxScore <= 0)
            ModelState.AddModelError(nameof(certificate.MaxScore), "Thang điểm tối đa phải lớn hơn 0.");

        if (!string.IsNullOrWhiteSpace(certificate.Code) &&
            await db.CertificateTypes.AnyAsync(x => x.Id != certificate.Id && x.Code.ToUpper() == certificate.Code))
            ModelState.AddModelError(nameof(certificate.Code), "Mã chứng chỉ đã tồn tại.");
    }
}

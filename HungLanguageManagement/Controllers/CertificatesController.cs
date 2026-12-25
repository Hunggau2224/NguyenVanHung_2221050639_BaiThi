using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class CertificatesController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.CertificateTypes.OrderBy(x => x.Name).ToListAsync());

    public IActionResult Create() => View(new CertificateType());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CertificateType certificate)
    {
        if (ModelState.IsValid)
        {
            db.CertificateTypes.Add(certificate);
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
        if (certificate != null)
        {
            db.CertificateTypes.Remove(certificate);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

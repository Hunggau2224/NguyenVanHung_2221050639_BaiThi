using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class StandardsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.OutputStandards.Include(x => x.StudyProgram).Include(x => x.CertificateType).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await PopulateSelects();
        return View(new OutputStandard());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OutputStandard standard)
    {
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
}

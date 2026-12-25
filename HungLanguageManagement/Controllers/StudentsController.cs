using HumgLanguageManagement.Data;
using HumgLanguageManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HumgLanguageManagement.Controllers;

public class StudentsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Students.Include(x => x.StudyProgram).OrderBy(x => x.StudentCode).ToListAsync());

    public async Task<IActionResult> Create()
    {
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.ToListAsync(), "Id", "Name");
        return View(new Student());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Student student)
    {
        if (ModelState.IsValid)
        {
            db.Students.Add(student);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.ToListAsync(), "Id", "Name");
        return View(student);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student == null) return NotFound();
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.ToListAsync(), "Id", "Name");
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Student student)
    {
        if (id != student.Id) return NotFound();
        if (ModelState.IsValid)
        {
            db.Update(student);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.StudyProgramId = new SelectList(await db.StudyPrograms.ToListAsync(), "Id", "Name");
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student != null)
        {
            db.Students.Remove(student);
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}

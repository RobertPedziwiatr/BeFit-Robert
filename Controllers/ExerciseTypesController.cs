using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers;
public class ExerciseTypesController(ApplicationDbContext db) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index() => View(await db.ExerciseTypes.AsNoTracking().OrderBy(x => x.Name).ToListAsync());
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var item = await db.ExerciseTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }
    [Authorize(Roles = "Administrator")]
    public IActionResult Create() => View(new ExerciseType());
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Create([Bind("Name,Description")] ExerciseType item)
    {
        await ValidateName(item);
        if (!ModelState.IsValid) return View(item);
        db.ExerciseTypes.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.ExerciseTypes.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Description")] ExerciseType input)
    {
        var item = await db.ExerciseTypes.FindAsync(id);
        if (item is null) return NotFound();
        input.Id = id;
        await ValidateName(input);
        if (!ModelState.IsValid) return View(input);
        item.Name = input.Name.Trim(); item.Description = input.Description;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.ExerciseTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Administrator")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.ExerciseTypes.FindAsync(id);
        if (item is null) return NotFound();
        if (await db.PerformedExercises.AnyAsync(x => x.ExerciseTypeId == id))
        {
            TempData["Error"] = "Nie można usunąć ćwiczenia używanego w historii treningów.";
            return RedirectToAction(nameof(Index));
        }
        db.ExerciseTypes.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    private async Task ValidateName(ExerciseType item)
    {
        item.Name = (item.Name ?? "").Trim();
        if (!string.IsNullOrEmpty(item.Name) && await db.ExerciseTypes.AnyAsync(x => x.Name == item.Name && x.Id != item.Id))
            ModelState.AddModelError(nameof(item.Name), "Taka nazwa ćwiczenia już istnieje.");
    }
}

using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers;
[Authorize]
public class PerformedExercisesController(ApplicationDbContext db, UserManager<IdentityUser> users) : Controller
{
    private string Uid => users.GetUserId(User)!;
    public async Task<IActionResult> Index() => View(await db.PerformedExercises.AsNoTracking()
        .Include(x => x.ExerciseType).Include(x => x.TrainingSession)
        .Where(x => x.UserId == Uid && x.TrainingSession!.UserId == Uid)
        .OrderByDescending(x => x.TrainingSession!.StartAt).ToListAsync());
    public async Task<IActionResult> Details(int id)
    {
        var item = await Owned().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }
    public async Task<IActionResult> Create(int? sessionId)
    {
        await FillOptions();
        return View(new PerformedExercise { TrainingSessionId = sessionId ?? 0 });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("TrainingSessionId,ExerciseTypeId,WeightKg,Sets,Repetitions")] PerformedExercise item)
    {
        await ValidateRelationships(item);
        ModelState.Remove(nameof(PerformedExercise.UserId));
        if (!ModelState.IsValid) { await FillOptions(); return View(item); }
        item.UserId = Uid;
        db.PerformedExercises.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await Owned().FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();
        await FillOptions();
        return View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("TrainingSessionId,ExerciseTypeId,WeightKg,Sets,Repetitions")] PerformedExercise input)
    {
        var item = await db.PerformedExercises.Include(x => x.TrainingSession)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid && x.TrainingSession!.UserId == Uid);
        if (item is null) return NotFound();
        await ValidateRelationships(input);
        ModelState.Remove(nameof(PerformedExercise.UserId));
        if (!ModelState.IsValid) { await FillOptions(); return View(input); }
        item.TrainingSessionId = input.TrainingSessionId; item.ExerciseTypeId = input.ExerciseTypeId;
        item.WeightKg = input.WeightKg; item.Sets = input.Sets; item.Repetitions = input.Repetitions;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var item = await Owned().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.PerformedExercises.Include(x => x.TrainingSession)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid && x.TrainingSession!.UserId == Uid);
        if (item is null) return NotFound();
        db.PerformedExercises.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    private IQueryable<PerformedExercise> Owned() => db.PerformedExercises.AsNoTracking()
        .Include(x => x.ExerciseType).Include(x => x.TrainingSession)
        .Where(x => x.UserId == Uid && x.TrainingSession!.UserId == Uid);
    private async Task ValidateRelationships(PerformedExercise item)
    {
        if (!await db.TrainingSessions.AnyAsync(x => x.Id == item.TrainingSessionId && x.UserId == Uid))
            ModelState.AddModelError(nameof(item.TrainingSessionId), "Wybierz własną sesję treningową.");
        if (!await db.ExerciseTypes.AnyAsync(x => x.Id == item.ExerciseTypeId))
            ModelState.AddModelError(nameof(item.ExerciseTypeId), "Wybierz istniejące ćwiczenie.");
    }
    private async Task FillOptions()
    {
        var sessions = await db.TrainingSessions.AsNoTracking().Where(x => x.UserId == Uid)
            .OrderByDescending(x => x.StartAt).ToListAsync();
        ViewBag.Sessions = new SelectList(sessions.Select(x => new { x.Id, Name = x.StartAt.ToString("dd.MM.yyyy HH:mm") }), "Id", "Name");
        var types = await db.ExerciseTypes.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
        ViewBag.Types = new SelectList(types, "Id", "Name");
    }
}

using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers;
[Authorize]
public class TrainingSessionsController(ApplicationDbContext db, UserManager<IdentityUser> users) : Controller
{
    private string Uid => users.GetUserId(User)!;
    public async Task<IActionResult> Index() => View(await db.TrainingSessions.AsNoTracking()
        .Where(x => x.UserId == Uid).OrderByDescending(x => x.StartAt).ToListAsync());
    public async Task<IActionResult> Details(int id)
    {
        var item = await db.TrainingSessions.AsNoTracking()
            .Include(x => x.PerformedExercises).ThenInclude(x => x.ExerciseType)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
        return item is null ? NotFound() : View(item);
    }
    public IActionResult Create() => View(new TrainingSession { StartAt = DateTime.Now.AddHours(-1), EndAt = DateTime.Now });
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StartAt,EndAt,Notes")] TrainingSession item)
    {
        ModelState.Remove(nameof(TrainingSession.UserId));
        if (!ModelState.IsValid) return View(item);
        item.UserId = Uid;
        db.TrainingSessions.Add(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.TrainingSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
        return item is null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("StartAt,EndAt,Notes")] TrainingSession input)
    {
        var item = await db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
        if (item is null) return NotFound();
        ModelState.Remove(nameof(TrainingSession.UserId));
        if (!ModelState.IsValid) return View(input);
        item.StartAt = input.StartAt; item.EndAt = input.EndAt; item.Notes = input.Notes;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.TrainingSessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
        return item is null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await db.TrainingSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == Uid);
        if (item is null) return NotFound();
        db.TrainingSessions.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

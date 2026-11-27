using BeFit.Data;
using BeFit.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers;
[Authorize]
public class StatisticsController(ApplicationDbContext db, UserManager<IdentityUser> users) : Controller
{
    public async Task<IActionResult> Index()
    {
        var uid = users.GetUserId(User)!;
        var since = DateTime.Now.AddDays(-28);
        // Grupowanie w pamięci po filtrowaniu i pobraniu WYŁĄCZNIE własnych danych.
        var entries = await db.PerformedExercises.AsNoTracking()
            .Include(x => x.TrainingSession).Include(x => x.ExerciseType)
            .Where(x => x.UserId == uid && x.TrainingSession!.UserId == uid
                && x.TrainingSession.StartAt >= since && x.TrainingSession.StartAt <= DateTime.Now)
            .ToListAsync();
        var rows = entries.GroupBy(x => new { x.ExerciseTypeId, Name = x.ExerciseType!.Name })
            .Select(group => new StatisticsRow
            {
                ExerciseName = group.Key.Name,
                TimesPerformed = group.Count(),
                TotalRepetitions = group.Sum(x => x.Sets * x.Repetitions),
                AverageWeight = Math.Round(group.Average(x => x.WeightKg), 2),
                MaximumWeight = group.Max(x => x.WeightKg)
            }).OrderBy(x => x.ExerciseName).ToList();
        ViewBag.Since = since;
        return View(rows);
    }
}

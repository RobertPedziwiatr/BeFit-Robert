using BeFit.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();
    public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
    public DbSet<PerformedExercise> PerformedExercises => Set<PerformedExercise>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<TrainingSession>().HasOne<IdentityUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PerformedExercise>().HasOne<IdentityUser>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<PerformedExercise>().HasOne(x => x.TrainingSession)
            .WithMany(x => x.PerformedExercises).HasForeignKey(x => x.TrainingSessionId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<PerformedExercise>().HasOne(x => x.ExerciseType)
            .WithMany(x => x.PerformedExercises).HasForeignKey(x => x.ExerciseTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<ExerciseType>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<TrainingSession>().HasIndex(x => new { x.UserId, x.StartAt });
        builder.Entity<PerformedExercise>().HasIndex(x => new { x.UserId, x.TrainingSessionId });
    }
}

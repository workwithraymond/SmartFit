using Microsoft.EntityFrameworkCore;
using SmartFit.API.Models;

namespace SmartFit.API.Data;

public class SmartFitDbContext : DbContext
{
    public SmartFitDbContext(
        DbContextOptions<SmartFitDbContext> options)
        : base(options)
    {
    }

    public DbSet<FitnessProfile> FitnessProfiles { get; set; }

    public DbSet<Exercise> Exercises { get; set; }

    public DbSet<ExerciseVideo> ExerciseVideos { get; set; }

    public DbSet<WorkoutPlan> WorkoutPlans { get; set; }
}
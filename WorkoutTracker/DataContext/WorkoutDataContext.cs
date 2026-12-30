using Microsoft.EntityFrameworkCore;
using System.Reflection;
using WorkoutTracker.Models;

namespace WorkoutTracker.DataContext;

public class WorkoutDataContext(DbContextOptions<WorkoutDataContext> options) : DbContext(options) 
{
    public DbSet<Workout> Workouts { get; set; }
    public DbSet<WorkoutExercise> WorkoutExercises { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<WorkoutSet> WorkoutSets { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkoutTracker.Models;

namespace WorkoutTracker.DataContext.Configurations;

public class WorkoutSetsConfig : IEntityTypeConfiguration<WorkoutSet>
{
    public void Configure(EntityTypeBuilder<WorkoutSet> builder)
    {
        builder.Property(x => x.Weight)
            .HasPrecision(6, 2);
        // An exercise in a workout can't have the same set number twice
        builder.HasIndex(x => new { x.WorkoutExerciseId, x.SetNumber }).IsUnique();

    }
}

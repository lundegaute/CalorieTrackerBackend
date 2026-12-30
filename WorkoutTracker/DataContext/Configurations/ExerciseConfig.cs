using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkoutTracker.Models;

namespace WorkoutTracker.DataContext.Configurations;

public class ExerciseConfig : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.HasIndex(x => x.Name)
            .IsUnique();
        builder.Property(x => x.Name)
            .HasMaxLength(100);


        builder.Property(x => x.MuscleGroup)
            .HasConversion<string>()
            .HasMaxLength(30);
    }
}

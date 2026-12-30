using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WorkoutTracker.Models;

namespace WorkoutTracker.DataContext.Configurations;

public class WorkoutConfig : IEntityTypeConfiguration<Workout>
{
    public void Configure(EntityTypeBuilder<Workout> builder)
    {
        builder.HasIndex(x => new { x.UserId, x.Date });

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

    }
}

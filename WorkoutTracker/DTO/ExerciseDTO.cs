using WorkoutTracker.Models;

namespace WorkoutTracker.DTO;

public class ExerciseDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public MuscleGroup MuscleGroup { get; set; }

}

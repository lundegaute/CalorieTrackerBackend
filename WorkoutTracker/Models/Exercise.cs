namespace WorkoutTracker.Models;

public class Exercise
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public MuscleGroup MuscleGroup { get; set; }

}

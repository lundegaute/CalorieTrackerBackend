namespace WorkoutTracker.DTO;

public class WorkoutDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateOnly Date { get; set; }
    public List<WorkoutExerciseDto> Exercises { get; set; } = [];
}

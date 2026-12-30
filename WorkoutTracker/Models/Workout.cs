namespace WorkoutTracker.Models;

public class Workout
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public required string Name { get; set; }
    public DateOnly Date {  get; set; }

    public List<WorkoutExercise> WorkoutExercises { get; set; } = [];
}

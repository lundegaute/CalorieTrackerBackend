namespace WorkoutTracker.Models;

public class Workout
{
    public int Id { get; set; }
    public required int UserId { get; set; }
    public required string Name { get; set; }
    public required DateOnly Date {  get; set; }

    public List<WorkoutExercise> WorkoutExercises { get; set; } = new List<WorkoutExercise>();
}

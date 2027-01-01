

namespace WorkoutTracker.DTO.Requests;

public class WorkoutRequest
{
    public required string Name { get; set; }
    public required DateTime Date { get; set; }
    public required List<WorkoutExerciseRequest> Exercises { get; set; } = new List<WorkoutExerciseRequest>();
}

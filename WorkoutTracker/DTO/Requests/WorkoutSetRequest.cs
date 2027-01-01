namespace WorkoutTracker.DTO.Requests;

public class WorkoutSetRequest
{
    public int? Reps { get; set; }
    public decimal? Weight { get; set; }
    public int SetNumber { get; set; }
    public bool IsCompleted { get; set; }
    public int WorkoutExerciseId { get; set; }
}

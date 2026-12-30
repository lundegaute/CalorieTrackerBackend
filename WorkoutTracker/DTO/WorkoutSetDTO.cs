namespace WorkoutTracker.DTO;

public class WorkoutSetDto
{
    public int Id { get; set; }
    public int SetNumber { get; set; }
    public decimal? Weight { get; set; }
    public int? Reps { get; set; }
    public bool IsCompleted { get; set; }

    // From the last time you did this exercise. Null if there is nothing to compare with
    public decimal? PreviousWeight { get; set; }
    public int? PreviousReps { get; set; }
}

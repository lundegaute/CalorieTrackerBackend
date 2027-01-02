using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.DTO.Requests;

public class UpdateWorkoutSetRequest
{
    [Range(1, int.MaxValue)]
    public required int SetNumber { get; set; }

    [Range(0, int.MaxValue)]
    public int? Reps { get; set; }

    // Max value matches HasPrecision(6, 2) in WorkoutSetsConfig
    [Range(0, 9999.99)]
    public decimal? Weight { get; set; }

    public required bool IsCompleted { get; set; }
}

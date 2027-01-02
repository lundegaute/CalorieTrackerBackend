using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.DTO.Requests;

public class UpdateWorkoutExerciseRequest
{
    [Range(1, int.MaxValue)]
    public required int Order { get; set; }
}

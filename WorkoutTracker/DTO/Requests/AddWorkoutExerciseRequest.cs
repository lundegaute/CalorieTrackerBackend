using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.DTO.Requests;

public class AddWorkoutExerciseRequest
{
    [Range(1, int.MaxValue)]
    public required int ExerciseId { get; set; }

    [Range(1, int.MaxValue)]
    public required int Order { get; set; }
}

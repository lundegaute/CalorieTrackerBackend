using System.ComponentModel.DataAnnotations;

namespace WorkoutTracker.DTO.Requests;

public class AddWorkoutRequest
{
    [StringLength(100)]
    public required string Name { get; set; }

    public required DateOnly Date { get; set; }
}

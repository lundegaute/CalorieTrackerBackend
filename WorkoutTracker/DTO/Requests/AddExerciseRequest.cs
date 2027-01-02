using System.ComponentModel.DataAnnotations;
using WorkoutTracker.Models;

namespace WorkoutTracker.DTO.Requests;

public class AddExerciseRequest
{
    [StringLength(100)]
    public required string Name { get; set; }

    [EnumDataType(typeof(MuscleGroup))]
    public required MuscleGroup MuscleGroup { get; set; }
}

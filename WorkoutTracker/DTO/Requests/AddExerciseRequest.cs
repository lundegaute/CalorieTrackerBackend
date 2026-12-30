using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using WorkoutTracker.Models;

namespace WorkoutTracker.DTO.Requests;

public class AddExerciseRequest
{
    public required string Name { get; set; }

    [EnumDataType(typeof(MuscleGroup))]
    public required MuscleGroup Musclegroup { get; set; }
}

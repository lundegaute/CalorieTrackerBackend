using System;
using System.Collections.Generic;
using System.Text;
using WorkoutTracker.Models;

namespace WorkoutTracker.DTO;

public class WorkoutExerciseDto
{
    public int Id { get; set; }
    public int Order { get; set; }
    public int ExerciseId { get; set; }
    public required string ExerciseName { get; set; }
    public MuscleGroup MuscleGroup { get; set; }
    public List<WorkoutSetDto> Sets { get; set; } = [];
}

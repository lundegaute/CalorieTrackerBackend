using System;
using System.Collections.Generic;
using System.Text;

namespace WorkoutTracker.Models;

public class WorkoutSet
{
    public int Id { get; set; }
    public int Reps { get; set; }
    public int Weight { get; set; }
    public int SetNumber { get; set; }

    public int WorkoutId { get; set; }
    public Workout Workout { get; set; } = null!;

    public int ExerciseId { get; set; }
    public required Exercise Exercise { get; set; } = null!;
}

using System;
using System.Collections.Generic;
using System.Text;

namespace WorkoutTracker.Models;

public class Workout
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int UserId { get; set; }
    public DateOnly Date {  get; set; }
    public List<WorkoutSet> Sets { get; set; }
}

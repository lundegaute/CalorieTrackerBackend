using System.Text.Json.Serialization;

namespace WorkoutTracker.Models;

[JsonConverter(typeof(JsonStringEnumConverter<MuscleGroup>))]
public enum MuscleGroup
{
    Shoulders = 1,
    Chest,
    Back,
    Biceps,
    Triceps,
    Abs,
    Glutes,
    Quadriceps,
    Hamstrings,
    Calves
}

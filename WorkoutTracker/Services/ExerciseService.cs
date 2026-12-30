using Microsoft.EntityFrameworkCore;
using WorkoutTracker.DataContext;
using WorkoutTracker.DTO;

namespace WorkoutTracker.Services;

public class ExerciseService(WorkoutDataContext context)
{

    public async Task<List<ExerciseDto>> GetAllExercises()
    {
        var exercises = await context.Exercises.ToListAsync();

        var res = exercises.Select(exe => new ExerciseDto
        {
            Id = exe.Id,
            Name = exe.Name,
            MuscleGroup = exe.MuscleGroup,
        }).ToList();

        return res;
    }

}

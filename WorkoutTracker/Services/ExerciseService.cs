using Microsoft.EntityFrameworkCore;
using WorkoutTracker.DataContext;
using WorkoutTracker.DTO;
using Shared.ServiceResult;
using Shared.DTO;
using WorkoutTracker.Interfaces;

namespace WorkoutTracker.Services;

public class ExerciseService(WorkoutDataContext context) : IExerciseService
{

    public async Task<ServiceResult<List<ExerciseDto>>> GetAllExercises()
    {
        var res = await context
            .Exercises
            .Select(exe => new ExerciseDto
            {
                Id = exe.Id,
                Name = exe.Name,
                MuscleGroup = exe.MuscleGroup,
            }).ToListAsync();

        return ServiceResult<List<ExerciseDto>>.Success(res);
    }
    public async Task<ServiceResult<ExerciseDto>> GetExerciseById(int id)
    {
        var res = await context.Exercises
            .Where(e => e.Id == id)
            .Select(e => new ExerciseDto
            {
                Id = e.Id,
                Name = e.Name,
                MuscleGroup = e.MuscleGroup,
            }).FirstOrDefaultAsync();

        if ( res is null)
            return ServiceResult<ExerciseDto>.NotFound($"Exercise not found with ID: {id}");


        return ServiceResult<ExerciseDto>.Success(res);
    }

}

using Microsoft.EntityFrameworkCore;
using Shared.ServiceResult;
using WorkoutTracker.DataContext;
using WorkoutTracker.DTO;
using WorkoutTracker.DTO.Requests;
using WorkoutTracker.Interfaces;
using WorkoutTracker.Models;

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

    public async Task<ServiceResult<ExerciseDto>> CreateExercise(AddExerciseRequest req)
    {
        var exercise = new Exercise
        {
            Name = req.Name,
            MuscleGroup = req.MuscleGroup,
        };
        context.Exercises.Add(exercise);
        await context.SaveChangesAsync();
        var exerciseDto = new ExerciseDto
        {
            Id = exercise.Id,
            Name = exercise.Name,
            MuscleGroup = exercise.MuscleGroup,
        };
        return ServiceResult<ExerciseDto>.Success(exerciseDto);
    }

    public async Task<ServiceResult<ExerciseDto>> UpdateExercise(int id, UpdateExerciseRequest req)
    {
        var exercise = await context.Exercises.FindAsync(id);
        if (exercise is null)
            return ServiceResult<ExerciseDto>.NotFound($"Exercise not found with ID: {id}");
        exercise.Name = req.Name;
        exercise.MuscleGroup = req.MuscleGroup;
        await context.SaveChangesAsync();
        var exerciseDto = new ExerciseDto
        {
            Id = exercise.Id,
            Name = exercise.Name,
            MuscleGroup = exercise.MuscleGroup,
        };
        return ServiceResult<ExerciseDto>.Success(exerciseDto);
    }

}

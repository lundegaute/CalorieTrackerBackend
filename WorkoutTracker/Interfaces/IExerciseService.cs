using Shared.ServiceResult;
using System;
using System.Collections.Generic;
using System.Text;
using WorkoutTracker.DTO;

namespace WorkoutTracker.Interfaces;

public interface IExerciseService
{
    Task<ServiceResult<List<ExerciseDto>>> GetAllExercises();
    Task<ServiceResult<ExerciseDto>> GetExerciseById(int Id);
}

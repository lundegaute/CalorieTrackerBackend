using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkoutTracker.DTO;
using WorkoutTracker.Interfaces;
using CalorieTracker.Extensions;

namespace CalorieTracker.Controllers.WorkoutController;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ExerciseController(IExerciseService exerciseService) : ControllerBase
{

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ExerciseDto>>>> GetAllExercises()
    {
        var res = await exerciseService.GetAllExercises();

        return this.ToActionResult(res);
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ExerciseDto>>> GetExerciseById(int id)
    {
        var res = await exerciseService.GetExerciseById(id);
        return this.ToActionResult(res);

    }

}

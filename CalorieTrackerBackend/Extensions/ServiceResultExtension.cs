using Microsoft.AspNetCore.Mvc;
using Shared.ServiceResult;
using Shared.DTO;

namespace CalorieTracker.Extensions;

public static class ServiceResultExtension
{
    public static ActionResult<ApiResponse<T>> ToActionResult<T>(this ControllerBase controller, ServiceResult<T> result)
    {
        if (result.Status == ResultStatus.Success)
            return controller.Ok(ApiResponse<T>.Success(result.Data!, StatusCodes.Status200OK));

        var statusCode = result.Status switch
        {
            ResultStatus.BadRequest => StatusCodes.Status400BadRequest,
            ResultStatus.NotFound => StatusCodes.Status404NotFound,
            ResultStatus.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var apiResponse = ApiResponse<T>.Failure(
            [result.Error!],
            [result.Status.ToString()], 
            statusCode);

        return controller.StatusCode(statusCode, apiResponse);

    }
}

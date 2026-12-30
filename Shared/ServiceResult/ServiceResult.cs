namespace Shared.ServiceResult
{
    public enum ResultStatus
    {
        Success,
        BadRequest,
        NotFound,
        Conflict
    }

    public record ServiceResult<T>(ResultStatus Status, T? Data, string? Error)
    {
        public static ServiceResult<T> Success(T data) => new (ResultStatus.Success, data, null);
        public static ServiceResult<T> BadRequest(string error) => new (ResultStatus.BadRequest, default, error);
        public static ServiceResult<T> NotFound(string error) => new (ResultStatus.NotFound, default, error);
        public static ServiceResult<T> Conflict(string error) => new (ResultStatus.Conflict, default, error);
    }
}

namespace SmartWarehouse.Api.Dtos;

public class ApiResult<T>
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }
    public string? ErrorCode { get; set; }

    public static ApiResult<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Message = message,
        Data = data
    };

    public static ApiResult<T> Fail(string message, string errorCode = "Validation") => new()
    {
        Success = false,
        Message = message,
        ErrorCode = errorCode
    };
}

namespace Streamfy.Application.Common.Shared;

public class ResultGeneric<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public static ResultGeneric<T> SuccessResponse(T data, string message = "")
        => new() { IsSuccess = true, Data = data, Message = message };

    public static ResultGeneric<T> FailureResponse(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors };
}
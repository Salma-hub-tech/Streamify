namespace Streamfy.Application.Common.Shared;

public class Result
{
    public bool IsSuccess { get; set; }

    public string? Message { get; set; }

    public List<string>? Errors { get; set; }

    public static Result SuccessResponse(string message = "")
        => new()
        {
            IsSuccess = true,
            Message = message
        };

    public static Result FailureResponse(
        string message,
        List<string>? errors = null)
        => new()
        {
            IsSuccess = false,
            Message = message,
            Errors = errors
        };
}
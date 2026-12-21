using System.Text.Json.Serialization;

namespace Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    [JsonIgnore]
    public int StatusCode { get; set; } = 200;

    public static ApiResponse<T> Ok(T? data, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T> { Success = true, Message = message, Data = data, StatusCode = statusCode };
    }

    public static ApiResponse<T> Fail(int statusCode, string message, List<string>? errors = null)
    {
        return new ApiResponse<T> { Message = message, Errors = errors ?? new List<string> { message }, StatusCode = statusCode };
    }
}

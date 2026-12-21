using System.Net;
using System.Text.Json.Serialization;

namespace Application.Common;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public T? Data { get; set; }
    public List<string> Errors { get; set; } = new();

    [JsonIgnore]
    public HttpStatusCode StatusCode { get; set; }

    public ApiResponse(HttpStatusCode statusCode, string message, T data) : this(statusCode, message)
    {
        Data = data;
    }

    public ApiResponse(HttpStatusCode statusCode, string message)
    {
        StatusCode = statusCode;
        Message = message;
        Success = (int)statusCode < 400;

        if (!Success)
            Errors.Add(message);
    }
}

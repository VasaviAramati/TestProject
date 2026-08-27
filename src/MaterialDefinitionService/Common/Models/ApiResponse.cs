namespace MaterialDefinitionService.Common.Models;

/// <summary>
/// Standard API response wrapper
/// </summary>
/// <typeparam name="T">The type of data in the response</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Response message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Response payload
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Validation errors (field name -> error messages)
    /// </summary>
    public Dictionary<string, List<string>>? Errors { get; set; }

    /// <summary>
    /// Error code constant
    /// </summary>
    public string? ErrorCode { get; set; }

    /// <summary>
    /// UTC timestamp of the response
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Creates a success response
    /// </summary>
    public static ApiResponse<T> Success(T data, string message = "Operation successful")
    {
        return new ApiResponse<T>
        {
            Message = message,
            Data = data,
            Timestamp = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Creates an error response
    /// </summary>
    public static ApiResponse<T> Error(string message, string errorCode, Dictionary<string, List<string>>? errors = null)
    {
        return new ApiResponse<T>
        {
            Message = message,
            ErrorCode = errorCode,
            Errors = errors,
            Timestamp = DateTime.UtcNow
        };
    }
}

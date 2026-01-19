namespace Services.Abstractions.DTOs.Common;

/// <summary>
/// Generic API response DTO
/// </summary>
/// <typeparam name="T">Data type</typeparam>
public record ApiResponse<T>
{
    /// <summary>
    /// Whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// Result message
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// Response data
    /// </summary>
    public T? Data { get; init; }
    
    /// <summary>
    /// List of errors (if any)
    /// </summary>
    public List<string>? Errors { get; init; }
    
    /// <summary>
    /// Create a successful response
    /// </summary>
    public static ApiResponse<T> Success(T data, string message = "Operation completed successfully")
        => new() { IsSuccess = true, Message = message, Data = data };
    
    /// <summary>
    /// Create a failure response
    /// </summary>
    public static ApiResponse<T> Failure(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors };
}

/// <summary>
/// API response DTO without data
/// </summary>
public record ApiResponse
{
    /// <summary>
    /// Whether the operation was successful
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// Result message
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// List of errors (if any)
    /// </summary>
    public List<string>? Errors { get; init; }
    
    /// <summary>
    /// Additional data (optional)
    /// </summary>
    public object? Data { get; init; }
    
    /// <summary>
    /// Create a successful response
    /// </summary>
    public static ApiResponse Success(string message = "Operation completed successfully")
        => new() { IsSuccess = true, Message = message };
    
    /// <summary>
    /// Create a successful response with data
    /// </summary>
    public static ApiResponse Success(string message, object data)
        => new() { IsSuccess = true, Message = message, Data = data };
    
    /// <summary>
    /// Create a failure response
    /// </summary>
    public static ApiResponse Failure(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors };
}

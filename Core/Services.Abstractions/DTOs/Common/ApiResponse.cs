namespace Services.Abstractions.DTOs.Common;

/// <summary>
/// DTO للاستجابة العامة
/// </summary>
/// <typeparam name="T">نوع البيانات</typeparam>
public record ApiResponse<T>
{
    /// <summary>
    /// هل العملية ناجحة
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// رسالة النتيجة
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// البيانات
    /// </summary>
    public T? Data { get; init; }
    
    /// <summary>
    /// قائمة الأخطاء (إن وجدت)
    /// </summary>
    public List<string>? Errors { get; init; }
    
    /// <summary>
    /// إنشاء استجابة ناجحة
    /// </summary>
    public static ApiResponse<T> Success(T data, string message = "Operation completed successfully")
        => new() { IsSuccess = true, Message = message, Data = data };
    
    /// <summary>
    /// إنشاء استجابة فاشلة
    /// </summary>
    public static ApiResponse<T> Failure(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors };
}

/// <summary>
/// DTO للاستجابة بدون بيانات
/// </summary>
public record ApiResponse
{
    /// <summary>
    /// هل العملية ناجحة
    /// </summary>
    public bool IsSuccess { get; init; }
    
    /// <summary>
    /// رسالة النتيجة
    /// </summary>
    public string Message { get; init; } = string.Empty;
    
    /// <summary>
    /// قائمة الأخطاء (إن وجدت)
    /// </summary>
    public List<string>? Errors { get; init; }
    
    /// <summary>
    /// إنشاء استجابة ناجحة
    /// </summary>
    public static ApiResponse Success(string message = "Operation completed successfully")
        => new() { IsSuccess = true, Message = message };
    
    /// <summary>
    /// إنشاء استجابة فاشلة
    /// </summary>
    public static ApiResponse Failure(string message, List<string>? errors = null)
        => new() { IsSuccess = false, Message = message, Errors = errors };
}

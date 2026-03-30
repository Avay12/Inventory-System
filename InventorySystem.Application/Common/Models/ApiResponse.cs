namespace InventorySystem.Application.Common.Models;

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> SuccessResult(T data, string? message = null) 
        => new ApiResponse<T> { Success = true, Data = data, Message = message };

    public static ApiResponse<T> FailureResult(List<string> errors, string? message = null) 
        => new ApiResponse<T> { Success = false, Errors = errors, Message = message };
    
    public static ApiResponse<T> FailureResult(string error, string? message = null) 
        => new ApiResponse<T> { Success = false, Errors = new List<string> { error }, Message = message };
}

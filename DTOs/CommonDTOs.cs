using System.Collections.Generic;

namespace budgetbuddy.API.DTOs
{
    /// <summary>
    /// Generic paginated result wrapper for list endpoints
    /// </summary>
    public class PaginatedResultDto<T>
    {
        public required List<T> Items { get; set; } = new();
        public required int PageNumber { get; set; }
        public required int PageSize { get; set; }
        public required int TotalPages { get; set; }
        public required int TotalCount { get; set; }
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }

    /// <summary>
    /// Generic API response wrapper for consistent response format
    /// </summary>
    public class ApiResponseDto<T>
    {
        public required bool Success { get; set; }
        public required string Message { get; set; }
        public T? Data { get; set; }
        public required List<string> Errors { get; set; } = new();

        public static ApiResponseDto<T> SuccessResponse(T data, string? message = null)
        {
            return new ApiResponseDto<T>
            {
                Success = true,
                Message = message ?? "Operation completed successfully",
                Data = data,
                Errors = new()
            };
        }

        public static ApiResponseDto<T> ErrorResponse(string message, List<string>? errors = null)
        {
            return new ApiResponseDto<T>
            {
                Success = false,
                Message = message ?? "An error occurred",
                Errors = errors ?? new()
            };
        }

        public static ApiResponseDto<T> ErrorResponse(string message, string error)
        {
            return new ApiResponseDto<T>
            {
                Success = false,
                Message = message ?? "An error occurred",
                Errors = new() { error }
            };
        }
    }
}
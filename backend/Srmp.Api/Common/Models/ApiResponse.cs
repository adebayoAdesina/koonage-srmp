namespace Srmp.Api.Common.Models
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string message = "Request successful", int statusCode = StatusCodes.Status200OK)
        {
            return new ApiResponse<T>
            {
                StatusCode = statusCode,
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> Fail(string message, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new ApiResponse<T>
            {
                StatusCode = statusCode,
                Success = false,
                Message = message
            };
        }
    }

    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static ApiResponse Ok(string message = "Request successful", int statusCode = StatusCodes.Status200OK)
        {
            return new ApiResponse
            {
                StatusCode = statusCode,
                Success = true,
                Message = message
            };
        }

        public static ApiResponse Fail(string message, int statusCode = StatusCodes.Status400BadRequest)
        {
            return new ApiResponse
            {
                StatusCode = statusCode,
                Success = false,
                Message = message
            };
        }
    }
}

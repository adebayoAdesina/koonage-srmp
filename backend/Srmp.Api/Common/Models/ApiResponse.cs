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
            return new ApiResponse<T> { StatusCode = statusCode, Success = true, Message = message, Data = data };
        }
    }
}

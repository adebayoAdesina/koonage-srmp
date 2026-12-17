namespace Srmp.Api.Common.Models
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public static ApiResponse Ok(string message = "Request successful", int statusCode = StatusCodes.Status200OK)
        {
            return new ApiResponse { StatusCode = statusCode, Success = true, Message = message };
        }
    }
}

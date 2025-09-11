namespace ServiceCatalogue.Shared.Response
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
        public int? StatusCode { get; set; }

        public ApiResponse()
        {
        }

        public ApiResponse(bool success, T data, string message, int? statusCode = null)
        {
            Success = success;
            Data = data;
            Message = message;
            StatusCode = statusCode;
        }

        public static ApiResponse<T> Ok(T data, string message = "Operation completed successfully.")
        {
            return new ApiResponse<T>(true, data, message);
        }

        public static ApiResponse<T> Fail(string message, T data = default)
        {
            return new ApiResponse<T>(false, data, message);
        }
    }
} 
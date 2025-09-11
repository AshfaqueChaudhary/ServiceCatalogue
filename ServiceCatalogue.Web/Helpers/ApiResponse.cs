using System.Net;

namespace ServiceCatalogue.Web.Helpers
{
    public class ApiResponse<T>
    {
        public ApiResponse() { }
        public bool IsSuccess { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
        public HttpStatusCode? StatusCode { get; set; }

        private ApiResponse(bool isSuccess, T data, string message, HttpStatusCode? statusCode)
        {
            IsSuccess = isSuccess;
            Data = data;
            Message = message;
            StatusCode = statusCode;
        }

        public static ApiResponse<T> Success(T data, string message = null) =>
            new ApiResponse<T>(true, data, message, HttpStatusCode.OK);

        public static ApiResponse<T> Error(string message, HttpStatusCode statusCode) =>
            new ApiResponse<T>(false, default, message, statusCode);

        public static ApiResponse<T> Unauthorized(string message = "Unauthorized") =>
            new ApiResponse<T>(false, default, message, HttpStatusCode.Unauthorized);

        public static ApiResponse<T> NotFound(string message = "Not Found") =>
            new ApiResponse<T>(false, default, message, HttpStatusCode.NotFound);

        public static ApiResponse<T> BadRequest(string message = "Bad Request") =>
            new ApiResponse<T>(false, default, message, HttpStatusCode.BadRequest);

        public static ApiResponse<T> Exception(string message = "An error occurred") =>
            new ApiResponse<T>(false, default, message, HttpStatusCode.InternalServerError);
    }
    //public class ApiSearchResponse<T>
    //{
    //    public bool Success { get; set; }
    //    //public string? Message { get; set; }
    //    //public T Data { get; set; }
    //    public IEnumerable<T> Data { get; set; } = new List<T>();
    //    public string Message { get; set; } = string.Empty;
    //}

}

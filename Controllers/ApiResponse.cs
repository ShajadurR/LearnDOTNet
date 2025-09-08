using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LearnDOTNet.Controllers
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public List<string> Errors { get; set; }
        public int StatusCode { get; set; }

        public DateTime Timestamp { get; set; }

        // Constructor for successful Response

        // akhene jodi ami pablic use kori tahole amar categoryController e new keyword dara object toiri kore call korte hobe, ApiResponse<List<CategoryReadDto>> 
        // R jodi private kori tahole amar controller e object toiri kore call korte hobe na, just return korte hobe
        // public ApiResponse(T data, int StatusCode, string message = "")
        // {
        //     Success = true;
        //     Data = data;
        //     Message = message;
        //     StatusCode = StatusCode;
        //     Errors = null;
        //     Timestamp = DateTime.UtcNow;
        // }

        private ApiResponse(bool success, string message, T? data, List<string> errors, int StatusCode)
        {
            Success = success;
            Data = data;
            Message = message;
            StatusCode = StatusCode;
            Errors = errors;
            Timestamp = DateTime.UtcNow;
        }

        // Static  method for creating a successful Response
        public static ApiResponse<T> CreateSuccessResponse(T? data, int statusCode, string message = "")
        {
            return new ApiResponse<T>(true, message, data, null, statusCode);
        }
        // Constructor for error Response
        // Ata program.cs e use hobe, jekhane amra error response return korbo
        public static ApiResponse<T> ErrorResponse(List<string> errors, int statusCode, string message = "")
        {
            return new ApiResponse<T>(false, message, default(T), errors, statusCode);
        }
    }
}
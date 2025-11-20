using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Responses
{
    public sealed record ApiResponse<T>
    {
        public bool Success { get; init; }
        public T Data { get; init; }
        public string Message { get; init; }
        public List<string> Errors { get; init; }

        public static ApiResponse<T> SuccessResponse(T data, string message = "Operation successful")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Data = data,
                Message = message,
                Errors = new List<string>()
            };
        }

        public static ApiResponse<T> FailureResponse(string message, List<string> errors = null)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Data = default,
                Message = message,
                Errors = errors ?? new List<string>()
            };
        }
    }
}

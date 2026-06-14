using System;
using System.Collections.Generic;
using System.Text;

namespace General.Common
{
    public static class ResponseHelper
    {
        public static ApiResponse<T> Success<T>(T data, string message = "Success")
        {
            return new ApiResponse<T>
            {
                ResponseStatus = true,
                ResponseCode = 200,
                ResponseMessage = message,
                ResponseData = data
            };
        }

        public static ApiResponse<T> Failure<T>(string message, int code = 500)
        {
            return new ApiResponse<T>
            {
                ResponseStatus = false,
                ResponseCode = code,
                ResponseMessage = message,
                ResponseData = default
            };
        }
    }
}

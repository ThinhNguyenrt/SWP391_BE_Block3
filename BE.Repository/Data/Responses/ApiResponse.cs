using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Repository.Data.Responses
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static ApiResponse<T> Ok(T data, string? msg = null)
            => new ApiResponse<T> { Success = true, Message = msg, Data = data };

        public static ApiResponse<T> Fail(string msg)
            => new ApiResponse<T> { Success = false, Message = msg };
    }
}

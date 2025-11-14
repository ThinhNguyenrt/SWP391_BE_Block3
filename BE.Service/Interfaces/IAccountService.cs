using BE.Repository.Data.Requests;
using BE.Repository.Data.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Service.Interfaces
{
    public interface IAccountService
    {
        Task<ApiResponse<IEnumerable<UserDto>>> GetAllAsync();
        Task<ApiResponse<UserDto>> GetByIdAsync(Guid id);
        Task<ApiResponse<UserDto>> CreateAsync(CreateUserRequest request);
        Task<ApiResponse<UserDto>> UpdateAsync(Guid id, UpdateUserRequest request);
        Task<ApiResponse<bool>> DeleteAsync(Guid id);
    }
}

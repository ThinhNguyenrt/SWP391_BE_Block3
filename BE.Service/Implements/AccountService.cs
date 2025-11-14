using BE.Repository.Data.Entities;
using BE.Repository.Data.Requests;
using BE.Repository.Data.Responses;
using BE.Repository.Interfaces;
using BE.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Service.Implements
{
    public class AccountService: IAccountService
    {
        private readonly IUserRepository _userRepo;
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public AccountService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<ApiResponse<IEnumerable<UserDto>>> GetAllAsync()
        {
            var users = await _userRepo.GetUsersWithRoleAsync();

            return new ApiResponse<IEnumerable<UserDto>>
            {
                Success = true,
                Data = users.Select(u => new UserDto
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    Username = u.Username,
                    RoleId = u.RoleId,
                    RoleName = u.Role?.RoleName
                })
            };
        }

        public async Task<ApiResponse<UserDto>> GetByIdAsync(Guid id)
        {
            var u = await _userRepo.GetByIdAsync(id);
            if (u == null) return new ApiResponse<UserDto> { Success = false, Message = "User not found." };

            return new ApiResponse<UserDto>
            {
                Success = true,
                Data = new UserDto
                {
                    UserId = u.UserId,
                    Email = u.Email,
                    Username = u.Username,
                    RoleId = u.RoleId,
                }
            };
        }

        public async Task<ApiResponse<UserDto>> CreateAsync(CreateUserRequest req)
        {
            var exist = await _userRepo.GetByEmailAsync(req.Email);
            if (exist != null)
                return new ApiResponse<UserDto> { Success = false, Message = "Email already exists." };

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Email = req.Email,
                Username = req.Username,
                RoleId = req.RoleId
            };

            user.Password = _passwordHasher.HashPassword(user, req.Password);

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            return new ApiResponse<UserDto>
            {
                Success = true,
                Message = "User created successfully.",
                Data = new UserDto
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    Username = user.Username,
                    RoleId = user.RoleId
                }
            };
        }

        public async Task<ApiResponse<UserDto>> UpdateAsync(Guid id, UpdateUserRequest req)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                return new ApiResponse<UserDto> { Success = false, Message = "User not found." };

            user.Email = req.Email;
            user.Username = req.Username;
            user.RoleId = req.RoleId;

            _userRepo.Update(user);
            await _userRepo.SaveChangesAsync();

            return new ApiResponse<UserDto>
            {
                Success = true,
                Data = new UserDto
                {
                    UserId = user.UserId,
                    Email = user.Email,
                    Username = user.Username,
                    RoleId = user.RoleId
                }
            };
        }

        public async Task<ApiResponse<bool>> DeleteAsync(Guid id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null)
                return new ApiResponse<bool> { Success = false, Message = "User not found." };

            _userRepo.Remove(user);
            await _userRepo.SaveChangesAsync();

            return new ApiResponse<bool> { Success = true, Data = true };
        }
    }
}

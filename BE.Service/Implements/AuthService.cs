using BE.Repository.Data.Entities;
using BE.Repository.Data.Requests;
using BE.Repository.Data.Responses;
using BE.Repository.Interfaces;
using BE.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BE.Service.Implements
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;
        private readonly PasswordHasher<User> _passwordHasher = new PasswordHasher<User>();

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        
        public async Task<ApiResponse<AuthResponse>> RegisterAsync(RegisterRequest request)
        {
            if (request.Password != request.ConfirmPassword)
            {
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "Password confirmation does not match."
                };
            }

            if (await _userRepo.GetByEmailAsync(request.Email) != null)
            {
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "Email already exists."
                };
            }

            var user = new User
            {
                UserId = Guid.NewGuid(),
                Username = request.Username,
                Email = request.Email,
                RoleId = 2 // default User
            };

            user.Password = _passwordHasher.HashPassword(user, request.Password);

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            return new ApiResponse<AuthResponse>
            {
                Success = true,
                Message = "Account registered successfully.",
                Data = new AuthResponse
                {
                    Success = true,
                    Message = "Registered successfully.",
                    Token = GenerateJwtToken(user),
                    User = new UserDto
                    {
                        UserId = user.UserId,
                        Email = user.Email,
                        Username = user.Username,
                        RoleId = user.RoleId
                    }
                }
            };
        }

        // -------------------- LOGIN --------------------
        public async Task<ApiResponse<AuthResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userRepo.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return new ApiResponse<AuthResponse>
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            return new ApiResponse<AuthResponse>
            {
                Success = true,
                Data = new AuthResponse
                {
                    Success = true,
                    Message = "Login successful.",
                    Token = GenerateJwtToken(user),
                    User = new UserDto
                    {
                        UserId = user.UserId,
                        Email = user.Email,
                        Username = user.Username,
                        RoleId = user.RoleId,
                        RoleName = user.Role?.RoleName
                    }
                }
            };
        }

        // -------------------- JWT TOKEN --------------------
        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
        new Claim("UserId", user.UserId.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role.RoleName)  // 🔥 Quan trọng
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}

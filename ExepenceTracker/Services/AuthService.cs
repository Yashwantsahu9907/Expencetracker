using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.DTO;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.EntityFrameworkCore;

namespace ExepenceTracker.Services
{
    public class AuthService : IAuthService      // inject AppDbContext
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponceResult<User>> LoginUser(LoginDto dto)
        {
            try
            {
                // Validate Request
                if (dto == null ||
                    string.IsNullOrWhiteSpace(dto.Email) ||
                    string.IsNullOrWhiteSpace(dto.Password))
                {
                    return new ResponceResult<User>
                    {
                        StatusCode = 400,
                        IsSuccess = false,
                        Message = "Email and Password are required.",
                        Data = null
                    };
                }

                // Check Email & Password
                var existingUser = await _context.Users.FirstOrDefaultAsync(x =>
                    x.Email == dto.Email &&
                    x.Password == dto.Password);

                if (existingUser == null)
                {
                    return new ResponceResult<User>
                    {
                        StatusCode = 401,
                        IsSuccess = false,
                        Message = "Invalid Email or Password.",
                        Data = null
                    };
                }
                // Login Success
                return new ResponceResult<User>
                {
                    StatusCode = 200,
                    IsSuccess = true,
                    Message = "Login Successful.",
                    Data = existingUser
                };
            }
            catch (Exception)
            {
                return new ResponceResult<User>
                {
                    StatusCode = 500,
                    IsSuccess = false,
                    Message = "Something went wrong. Please try again later.",
                    Data = null
                };
            }
        }


        // Register Service

        public async Task<ResponceResult<User>> RegisterUser(RegisterDto dto)
        {
            try
            {
                var existing = await _context.Users.AnyAsync(x => x.Email == dto.Email);
                if (existing)
                {
                    return new ResponceResult<User>
                    {
                        StatusCode = 401,
                        IsSuccess = false,
                        Message = "Email Already exist, please register with new email",
                        Data = null
                    };
                }

                _context.Users.Add(new Entities.User
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Password = dto.Password,
                    CreatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
                return new ResponceResult<User>
                {
                    StatusCode = 200,
                    IsSuccess = true,
                    Message = "Register successfully",
                    Data = null
                };
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
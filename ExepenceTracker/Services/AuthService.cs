using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.DTO;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace ExepenceTracker.Services;

public class AuthService : IAuthService      // inject AppDbContext
{
    private readonly AppDbContext _context;
    public AuthService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<ResponceResult<LoginResponseDto>> LoginUser(LoginDto dto)
    {
        try
        {
            // Validate Request
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return new ResponceResult<LoginResponseDto>
                {
                    StatusCode = 400,
                    IsSuccess = false,
                    Message = "Email and Password are required.",
                    Data = null
                };
            }
            // Check User By Email
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (existingUser == null)
            {
                return new ResponceResult<LoginResponseDto>
                {
                    StatusCode = 401,
                    IsSuccess = false,
                    Message = "Invalid Email or Password.",
                    Data = null
                };
            }
            // Verify Password
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, existingUser.Password);

            if (!isPasswordValid)
            {
                return new ResponceResult<LoginResponseDto>
                {
                    StatusCode = 401,
                    IsSuccess = false,
                    Message = "Invalid Password.",
                    Data = null
                };
            }
            // Generate JWT Token
            var token = GetJwtToken(existingUser);
            
            // Login Success
            return new ResponceResult<LoginResponseDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Login Successfully",
               
                Data = new LoginResponseDto
                {
                    Token = token,
                    Message = "User Exist"

                }
            };
        }
        catch (Exception)
        {
            return new ResponceResult<LoginResponseDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = "Something went wrong. Please try again later.",
                Data = null
            };
        }
    }

    // JWT AUTHENTICATION
    private string GetJwtToken(User user)
    {
        var claims = new[]    // Create claims  just like a identity card
        {
             new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),  //password will not pass here due to security risk
             new Claim(ClaimTypes.Email, user.Email),
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("KQfjRjiANL52Xtdzq7x6a42JU9XGlJQ8")
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: "ExpenseTrackerApi",
            audience: "ExpenseTrackerUser",
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(30),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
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
                   
                };
            }

            _context.Users.Add(new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Password save in DB in hash form
                CreatedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return new ResponceResult<User>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Register successfully",
               
            };
        }
        catch (Exception)
        {
            throw;
        }
    }
}
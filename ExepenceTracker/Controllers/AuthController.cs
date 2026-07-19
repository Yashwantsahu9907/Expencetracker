using ExepenceTracker.Dto;
using ExepenceTracker.DTO;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ExepenceTracker.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    // Dependency injection  inject IAuthService
    private readonly IAuthService _authService;
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var result = await _authService.LoginUser(loginDto);

            if (!result.IsSuccess)
            {
                return StatusCode(result.StatusCode, result);
            }

            return Ok(result);
        }
        catch (Exception )
        {
            return StatusCode(500, ResponceResult<string>.Failure(
                "Something went wrong. Please try again later.",
                500
            ));
        }
    }


    // Registerd Api
    [HttpPost("Register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterDto registerDto)
    {
        try
        {
            var result = await _authService.RegisterUser(registerDto);
            if(!result.IsSuccess)
                return Ok(ResponceResult<string>.Failure("Email Already exist, please register with new email", 0));

            return Ok(ResponceResult<string>.Success("Register successfully", null));
        }
        catch (Exception)
        {
            throw;
        }
    }
}

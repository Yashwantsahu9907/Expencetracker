
using ExepenceTracker.Dto;
using ExepenceTracker.DTO;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;

namespace ExepenceTracker.IServices;

public interface IAuthService
{
    Task<ResponceResult<LoginResponseDto>> LoginUser(LoginDto dto);
    Task<ResponceResult<User>> RegisterUser(RegisterDto dto);
}

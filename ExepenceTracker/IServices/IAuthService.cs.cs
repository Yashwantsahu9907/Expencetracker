
using ExepenceTracker.Dto;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;

namespace ExepenceTracker.IServices;

public interface IAuthService
{
    Task<ResponceResult<User>> LoginUser(LoginDto dto);
}

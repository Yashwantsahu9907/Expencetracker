using ExepenceTracker.Dto;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;

namespace ExepenceTracker.IServices
{
    public interface ICategoryService
    {
        Task<ResponceResult<User>> CreateCategory(CategoryDto dto);
    }
}

using ExepenceTracker.Dto;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;

namespace ExepenceTracker.IServices
{
    public interface ICategoryService
    {
        Task<ResponceResult<CategoryDto>> CreateCategory(CategoryDto dto);
        Task<ResponceResult<List<CategoryDto>>> GetAllCategoryAsync();
        Task<ResponceResult<CategoryUpdateDto>> UpdateCategory(CategoryUpdateDto dto);
        Task<ResponceResult<bool>> DeleteCategory(int id);
        Task<ResponceResult<CategoryDto>> GetCategoryById(int id);
    }
}

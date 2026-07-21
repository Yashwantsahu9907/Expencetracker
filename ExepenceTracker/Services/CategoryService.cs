using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.DTO;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.EntityFrameworkCore;

namespace ExepenceTracker.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;   // dependency injection
    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    // Create Category
    public async Task<ResponceResult<CategoryDto>> CreateCategory(CategoryDto dto)
    {
        try
        {
            var category = new Category   // Create a new Category object
            {
                Name = dto.Name,
                CreatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return new ResponceResult<CategoryDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Category Added Successfully",
                Data = new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name
                }
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<CategoryDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }

    // Get All Categories
    public async Task<ResponceResult<List<CategoryDto>>> GetAllCategoryAsync()
    {
        try
        {
            // Read all categories except deleted categories
            var categories = await _context.Categories
                .Where(x => !x.IsDeleted).AsNoTracking().Select(x => new CategoryDto
                {
                    Id = x.Id,  
                    Name = x.Name
                }).ToListAsync();
            return new ResponceResult<List<CategoryDto>>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Categories Found Successfully",
                Data = categories
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<List<CategoryDto>>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }

    // Get Category By Id
    public async Task<ResponceResult<CategoryDto>> GetCategoryById(int id)
    {
        try
        {
            var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (category == null)
            {
                return new ResponceResult<CategoryDto>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Category Not Found"
                };
            }

            return new ResponceResult<CategoryDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Category Found Successfully",

                Data = new CategoryDto
                {
                    Id = category.Id,
                    Name = category.Name
                }
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<CategoryDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }

    // Update Category
    public async Task<ResponceResult<CategoryUpdateDto>> UpdateCategory(CategoryUpdateDto dto)
    {
        try
        {
            // Find category by Id
            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == dto.Id && !x.IsDeleted);

            if (category == null)
            {
                return new ResponceResult<CategoryUpdateDto>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Category Not Found"
                };
            }
            category.Name = dto.Name;  // Update category name
            await _context.SaveChangesAsync();
            return new ResponceResult<CategoryUpdateDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Category Updated Successfully",

                Data = new CategoryUpdateDto
                {
                    Id = category.Id,
                    Name = category.Name
                }
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<CategoryUpdateDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }

    // Delete Category 
    public async Task<ResponceResult<bool>> DeleteCategory(int id)
    {
        try
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            if (category == null)
            {
                return new ResponceResult<bool>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Category Not Found",
                    Data = false
                };
            }

            category.IsDeleted = true;
            category.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponceResult<bool>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Category Deleted Successfully",
                Data = true
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<bool>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message,
                Data = false
            };
        }
    }
}
using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.DTO;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExepenceTracker.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;
    public CategoryService(AppDbContext context)
    {
        _context = context;
    }
    public async Task<ResponceResult<User>> CreateCategory(CategoryDto dto)
    {
        try
        {
            var category = new Category
            {
                Name = dto.Name,
                CreatedAt = DateTime.UtcNow
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();


            return new ResponceResult<User>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Category Added",
                Data = null
            };
        }


        catch (Exception)
        {
            throw;
        }
    }


    // Get All category
    public async Task<List<CategoryDto>> GetAllCategoryAsync()
    {
        try
        {
            return await _context.Categories  // Reasd data from databse
                .AsNoTracking()
                .Select(x => new CategoryDto
                {
                    Name = x.Name
                })
                .ToListAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }


    // Update  category
    public async Task<ResponceResult<CategoryUpdateDto>> UpdateCategory(CategoryUpdateDto dto)
    {
        try
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (category == null)
            {
                throw new Exception("Category not found");
            }
            category.Name = dto.Name;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return new ResponceResult<CategoryUpdateDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "category Update successfully",
                Data = new CategoryUpdateDto
                {
                  Id = dto.Id,
                   Name = dto.Name
                }
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<CategoryUpdateDto>
            {
                StatusCode = 400,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }


    // Delete Ctegory
    public async Task<ResponceResult<bool>> DeleteCategory(int id )
    {
        try
        {
            var category = await _context.Categories
               .FirstOrDefaultAsync();
            if (category == null)
            {
                throw new Exception("Category not found");
            }
          

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return new ResponceResult<bool>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "category deleted successfully",
               
              
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<bool>
            {
                StatusCode = 400,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }
}

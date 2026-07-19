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
    public async Task<ResponceResult<List<CategoryDto>>> GetAllCategoryAsync()
    {
        try
        {
            var categories = await _context.Categories.AsNoTracking().Select(x => new CategoryDto  // read data from database
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync();

            return new ResponceResult<List<CategoryDto>>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "All Data",
                Data = categories
            };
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
            category.Name = dto.Name;   // name update here  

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
               .FirstOrDefaultAsync(x => x.Id == id);
           
            if (category == null)
            {
                throw new Exception("Category not found");
            }

            category.IsDeleted = true;
           

            _context.Categories.Update(category);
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


    // get category by id

    public async Task<ResponceResult<CategoryDto>> GetCategoryById(int id)
    {
        try
        {
           
            var category = await _context.Categories.FirstOrDefaultAsync(x => x.Id == id  && x.IsDeleted == false);
            if (category == null)
            {
                throw new Exception("Category not found");
            }

            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };

            return new ResponceResult<CategoryDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Data find successfully",
                Data = categoryDto

            };
        }
        catch (Exception)
        {
            throw;
        }
    }
}

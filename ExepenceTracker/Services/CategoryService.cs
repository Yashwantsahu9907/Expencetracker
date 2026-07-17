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
            _context.Add(category);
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
}

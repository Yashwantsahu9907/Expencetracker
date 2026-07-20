using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.EntityFrameworkCore;

namespace ExepenceTracker.Services;

public class ExpenceService : IExpenceService
{
    private readonly AppDbContext _context;
    public ExpenceService(AppDbContext context)
    {
        _context = context;
    }

    // Create Exapance
    public async Task<ResponceResult<ExpenceDto>> CreateExpense(ExpenceDto dto, int userId)
    {
        try
        {
            var expense = new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                Description = dto.Description,
                CategoryId = dto.CategoryId,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();

            return new ResponceResult<ExpenceDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Expense Added",
                Data = new ExpenceDto
                {
                    Id = expense.Id,
                    Title = expense.Title,
                    Amount = expense.Amount,
                    Description = expense.Description,
                    CategoryId = expense.CategoryId
                }
            };
        }
        catch (Exception    )
        {
            return new ResponceResult<ExpenceDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = "Expense not added"
            };
        }
    }
        

    // Update Expence
    public async Task<ResponceResult<ExpenceUpdateDto>> UpdateExpence(ExpenceUpdateDto dto, int userId)
    {
        try
        {
            var expense = await _context.Expenses.FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == userId && !x.IsDeleted);   // find expence of login user
            if (expense == null)
            {
                return new ResponceResult<ExpenceUpdateDto>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Expence not found."
                };
            }
            // Check category exists
            var category = await _context.Categories
                .FirstOrDefaultAsync(x => x.Id == dto.CategoryId && !x.IsDeleted);

            if (category == null)
            {
                return new ResponceResult<ExpenceUpdateDto>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Category not found."
                };
            }
            expense.Title = dto.Title;
            expense.Amount = dto.Amount;
            expense.Description = dto.Description;
            expense.CategoryId = dto.CategoryId;
            expense.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return new ResponceResult<ExpenceUpdateDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Expence Updated Successfully",
                Data = dto
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<ExpenceUpdateDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }


    // Delete Expense
    public async Task<ResponceResult<bool>> DeleteExpence(int id, int userId)
    {
        try
        {
            var expence = await _context.Expenses.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.IsDeleted);
            if (expence == null)
            {
                return new ResponceResult<bool>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Expence not Found"
                };
            }
            expence.IsDeleted = true;  // soft delete deletd only dynamically but sore in DB and mark deleted
            expence.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new ResponceResult<bool>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Expence deleted successfully"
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

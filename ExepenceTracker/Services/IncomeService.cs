using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.Entities;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExepenceTracker.Services;

public class IncomeService : IIncomeService
{
    private readonly AppDbContext _context;
    public IncomeService(AppDbContext context)
    {
        _context = context;
    }

    // Create income
    public async Task<ResponceResult<IncomeDto>> CreateIncome(IncomeDto dto, int userId)
    {
        try
        {
            var income = new Income
            {
                Title = dto.Title,
                Amount = dto.Amount,
                IncomeDate = dto.IncomeDate,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };
            _context.Incomes.Add(income);
            await _context.SaveChangesAsync();

            return new ResponceResult<IncomeDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Income Added Successfully",
                Data = new IncomeDto
                {
                    Id = income.Id,
                    Title = income.Title,
                    Amount = income.Amount,
                    IncomeDate = income.IncomeDate,
                    CreatedAt = income.CreatedAt
                    
                }
            };
        }
        catch (Exception )
        {
            return new ResponceResult<IncomeDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = "Income not added"
            };
        }
    }


    // Update Income
    public async Task<ResponceResult<IncomeUpdateDto>> UpdateIncome(IncomeUpdateDto dto, int userId)
    {
        try
        {
            var income = await _context.Incomes.FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == x.UserId && !x.IsDeleted);
            if (income == null)
            {
                return new ResponceResult<IncomeUpdateDto>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Income not found"
                };
            }
                income.Id = dto.Id;
                income.Title = dto.Title;
                income.Amount = dto.Amount;
                income.IncomeDate = dto.IncomeDate;
                income.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return new ResponceResult<IncomeUpdateDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "income Updated Successfully",
                Data = dto
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<IncomeUpdateDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message= ex.Message
            };
        }
    }

    // Delete income
    public async Task<ResponceResult<bool>> DeleteIncome(int id , int  userId)
    {
        try
        {
            var income = await _context.Incomes.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId && !x.IsDeleted);
            if(income == null)
            {
                return new ResponceResult<bool>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "User and income not found"
                };
            }
            income.IsDeleted = true;
            income.UpdatedAt= DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new ResponceResult<bool>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "Income Deleted successfullly"
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<bool>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }


    // Get Element vy id
    public async Task <ResponceResult<IncomeDto>> GetIncomeById(int id, int userId)
    {
        try
        {
            var income = _context.Incomes.AsNoTracking().FirstOrDefault(x => x.Id == id && x.UserId == userId && !x.IsDeleted);
            if (income == null)
            {
                return new ResponceResult<IncomeDto>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "Income not found"    
                };
            }
            return new ResponceResult<IncomeDto>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "income found successfully",
                Data = new IncomeDto
                {
                    Id = income.Id,
                    Title = income.Title,
                    Amount = income.Amount,
                    IncomeDate = income.IncomeDate,
                    CreatedAt = income.CreatedAt
                }
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<IncomeDto>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }

    // Get All income
    public async Task<ResponceResult<List<IncomeDto>>> GetAllIncome(int id, int userId)
    {
        try
        {
            var income = await _context.Incomes.Where(x => x.UserId == userId && !x.IsDeleted).AsNoTracking().Select(x => new IncomeDto {
                Id = x.Id,
                Amount = x.Amount,
                Title = x.Title,
                IncomeDate = x.IncomeDate,
                CreatedAt = x.CreatedAt 
            }).ToListAsync();
            if (!income.Any())
            {
                return new ResponceResult<List<IncomeDto>>
                {
                    StatusCode = 404,
                    IsSuccess = false,
                    Message = "No income found"
                };
            }
            return new ResponceResult<List<IncomeDto>>
            {
                StatusCode = 200,
                IsSuccess = true,
                Message = "All income found successfully",
                Data = income
            };
        }
        catch (Exception ex)
        {
            return new ResponceResult<List<IncomeDto>>
            {
                StatusCode = 500,
                IsSuccess = false,
                Message = ex.Message
            };
        }
    }
}

using ExepenceTracker.Data;
using ExepenceTracker.Dto;
using ExepenceTracker.GenericResponce;
using ExepenceTracker.IServices;

namespace ExepenceTracker.Services;

public class ExpensService : IExpenseService
{
    private readonly AppDbContext _context;
    public ExpensService(AppDbContext context)
    {
        _context = context;
    }

    // Create Exapance
    //public async Task<ResponceResult<ExpenseDto>> CreateExpense(ExpenseDto dto)
    //{
    //    try
    //    {
    //        var Expense = new ExpenseDto
    //        {
    //            Title = dto.Title,
    //            Amount = dto.Amount,
    //            Description = dto.Description,
                

    //        };
    //    }
    //    catch (Exception )
    //    {
    //        throw;
    //    }
    //}
}

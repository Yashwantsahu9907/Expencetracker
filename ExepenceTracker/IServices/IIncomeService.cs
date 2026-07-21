using ExepenceTracker.Dto;
using ExepenceTracker.GenericResponce;

namespace ExepenceTracker.IServices;

public interface IIncomeService
{
    Task<ResponceResult<IncomeDto>> CreateIncome(IncomeDto dto, int userId);
    Task<ResponceResult<IncomeUpdateDto>> UpdateIncome(IncomeUpdateDto dto, int userId);
    Task<ResponceResult<bool>> DeleteIncome(int id, int userId);
    Task<ResponceResult<IncomeDto>> GetIncomeById(int id, int userId);
    Task<ResponceResult<List<IncomeDto>>> GetAllIncome(int id, int userId);
}

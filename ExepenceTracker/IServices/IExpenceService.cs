using ExepenceTracker.Dto;
using ExepenceTracker.GenericResponce;

namespace ExepenceTracker.IServices
{
    public interface IExpenceService
    {
        Task<ResponceResult<ExpenceDto>> CreateExpense(ExpenceDto dto, int userId);
        Task<ResponceResult<ExpenceUpdateDto>> UpdateExpence(ExpenceUpdateDto dto, int userId);
        Task<ResponceResult<bool>> DeleteExpence(int id, int userId);
        Task<ResponceResult<ExpenceDto>> GetExpenceById(int id, int userId);
        Task<ResponceResult<List<ExpenceDto>>> GetAllExpence( int userId);
    }
}

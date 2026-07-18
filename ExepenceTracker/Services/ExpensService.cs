using ExepenceTracker.Data;
using ExepenceTracker.IServices;

namespace ExepenceTracker.Services
{
    public class ExpensService : IExpenseService
    {
        private readonly AppDbContext _context;
        public ExpensService(AppDbContext context)
        {
            _context = context;
        }
    }
}

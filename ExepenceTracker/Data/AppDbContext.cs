using ExepenceTracker.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExepenceTracker.Data
{
    public class AppDbContext : DbContext  // inherit DB context
    {
        public AppDbContext(DbContextOptions options) : base(options)   // it help in run migration
        {

        }

       
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Income> Incomes { get; set; }
    }
}

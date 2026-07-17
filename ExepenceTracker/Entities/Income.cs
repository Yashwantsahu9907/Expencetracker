using System.ComponentModel.DataAnnotations.Schema;

namespace ExepenceTracker.Entities;

public class Income : BaseEntity
{
    public decimal Amount { get; set; }
    public string Title { get; set; }
   
    public DateTime IncomeDate { get; set; }
    // Foreign key 
    public int UserId { get; set; }
    [ForeignKey(nameof(UserId))]
    // navigation property
    public User User { get; set; }
}

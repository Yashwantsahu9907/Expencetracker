using System.ComponentModel.DataAnnotations;

namespace ExepenceTracker.Entities;

public class Category : BaseEntity
{
    [Required]
    public string Name { get; set; }

}

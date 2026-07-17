using System.ComponentModel.DataAnnotations;  // use this because it contain validation attributes it help we use [Required]

namespace ExepenceTracker.Entities;

public class User : BaseEntity
{
    [Required]
    public string Name { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
}

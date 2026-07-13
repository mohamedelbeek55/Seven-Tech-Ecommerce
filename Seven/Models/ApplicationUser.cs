using Microsoft.AspNetCore.Identity;
using Seven.Models;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public class ApplicationUser : IdentityUser
{
    [Key]
    //public int userId { get; set; }
    [Required]
    [DisplayName("Full Name")]
    [MinLength(10)]
    [MaxLength(50)]
    public string FullName { get; set; }

    public string? Address { get; set; }

    public string UserGroup { get; set; }

    public ICollection<Order> Orders { get; set; }
    public ICollection<Review> Reviews { get; set; }
}

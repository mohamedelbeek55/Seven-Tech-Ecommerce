using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seven.Models
{
    public class Review
    {
        [Key]
        public int ID { get; set; }

        public int Rating { get; set; }

        public string Opinion { get; set; }

        [DisplayName("Created At")]
        public DateTime Created_at { get; set; }

        [Required]
        public string UserID { get; set; }

        [ForeignKey("UserID")]
        [ValidateNever]
        public ApplicationUser User { get; set; }

        [Required]
        public int ProdID { get; set; }

        [ForeignKey("ProdID")]
        [ValidateNever]
        public Product Product { get; set; }
    }
}
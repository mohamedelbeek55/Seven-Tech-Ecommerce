using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Seven.Models
{
    public class Product
    {
        [Key,DisplayName("Product ID")]
        public int ProdID { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public float Price { get; set; }
        public string? ImagePath { get; set; }

        [Required,DisplayName("In Stock")]
        public int Instock { get; set; }
        [DisplayName("Category ID")]
        public int CategoryID { get; set; }
        [ValidateNever]
        public Category Category { get; set; }
        [ValidateNever]
        public int BrandID { get; set; }
        [ValidateNever]
        public Brand Brand { get; set; }
        [ValidateNever]
        public ICollection<Order_item> Order_items { get; set; }
        [ValidateNever]
        public ICollection<Review> Reviews { get; set; }
        
    }
}

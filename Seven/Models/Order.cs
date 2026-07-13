    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    namespace Seven.Models
    {
        public class Order
        {
            [Key]
            public int ID { get; set; }
            [Required, DisplayName("Total Price")]
            public float Total_Price { get; set; }
            [Required,DisplayName("Created At")]
            public DateTime Created_at { get; set; }
            public float Discount { get; set; }
            public string UserID { get; set; }
            public ApplicationUser User { get; set; }
            [ValidateNever]
            public ICollection<Order_item> Order_items { get; set; }
            public Shipping Shipping { get; set; }
        }
    }
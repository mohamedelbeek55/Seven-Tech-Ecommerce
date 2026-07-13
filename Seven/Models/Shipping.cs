using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Seven.Models
{
    public class Shipping
    {
        [Key]
        public int ID { get; set; }
        public string Shipping_address { get; set; }
        [Required, DisplayName("Shipping Address")]
        public string Shipping_method { get; set; }
        [Required, DisplayName("Shipping Method")]
        public int Tracking_number { get; set; }
        [DisplayName("Tracking Number")]
        public int OrderID { get; set; }
        public Order Order { get; set; }
    }
}

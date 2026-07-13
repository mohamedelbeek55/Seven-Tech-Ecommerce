using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Seven.Models
{
    public class Order_item
    {
        [Key]
        public int ID { get; set; }
        [Required,DisplayName("Row Total")]
        public float Row_Total { get; set; }
        [Required]
        public int Quantity { get; set; }
        public int OrderID { get; set; }
        public Order Order { get; set; }
        public int ProdID { get; set; }
        public Product Product { get; set; }
    }
}

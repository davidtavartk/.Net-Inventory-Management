using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        [Required]
        public string Order_type { get; set; } = string.Empty;

        [Required]
        [ForeignKey("Customer")]
        public int customerID { get; set; }

        public Customer? Customer { get; set; }
    }
}

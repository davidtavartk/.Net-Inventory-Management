using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Models
{
    public class ProductType
    {
        [Key]
        public int TypeId { get; set; }

        [Required]
        public string TypeName { get; set; } = string.Empty;
    }
}

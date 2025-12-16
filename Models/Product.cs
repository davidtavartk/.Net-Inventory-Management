using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Type { get; set; } = string.Empty;

        [Required]
        public int Amount { get; set; }

        [Required]
        public string Color { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public string? Description { get; set; }
    }
}

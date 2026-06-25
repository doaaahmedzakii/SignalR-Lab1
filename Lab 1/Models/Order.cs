using System.ComponentModel.DataAnnotations;

namespace Lab_1.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? ItemName { get; set; }

        public int Count { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace authUserApi.Models.DTOs
{
    public class NewOrderDto
    {
        public Guid? UserId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "A rendelés üres")]
        public List<NewOrderItemDto> Items { get; set; } = new();
    }

    public class NewOrderItemDto
    {
        public Guid ProductId { get; set; }

        [Range(40, 45, ErrorMessage = "A méret 40 és 45 között lehet")]
        public int Size { get; set; }

        [Range(1, 10, ErrorMessage = "A darabszám 1 és 10 között lehet")]
        public int Quantity { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Talabat2.apis.DTOs
{
    public class CustomerBasketDto
    {
        [Required]
        public string Id { get; set; } = null!;

        public List<BasketItemDto> Items { get; set; } = new();
    }
}

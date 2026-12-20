using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.Cart
{
    public class AddToCartVM
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; } = 1;

        public string? ReturnUrl { get; set; }
    }
}

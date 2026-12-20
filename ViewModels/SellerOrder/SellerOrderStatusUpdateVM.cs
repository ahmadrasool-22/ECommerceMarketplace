using System.ComponentModel.DataAnnotations;
using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.ViewModels.SellerOrder
{
    public class SellerOrderStatusUpdateVM
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public OrderStatus NewStatus { get; set; }

        [MaxLength(500, ErrorMessage = "Cancellation reason cannot exceed 500 characters.")]
        public string? CancellationReason { get; set; }
    }
}

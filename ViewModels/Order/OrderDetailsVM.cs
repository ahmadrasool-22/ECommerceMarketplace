using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.ViewModels.Order
{
    public class OrderDetailsVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public string ShippingAddress { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? CustomerNotes { get; set; }
        public string? CancellationReason { get; set; }
        public DateTime? CancelledAt { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemVM> Items { get; set; } = new List<OrderItemVM>();
    }
}

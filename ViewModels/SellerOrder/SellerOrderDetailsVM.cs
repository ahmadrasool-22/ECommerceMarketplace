using ECommerceMarketplace.Models.Enums;

namespace ECommerceMarketplace.ViewModels.SellerOrder
{
    public class SellerOrderDetailsVM
    {
        public int OrderId { get; set; }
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

        public List<SellerOrderItemVM> Items { get; set; } = new List<SellerOrderItemVM>();
        public decimal SellerTotal => Items.Sum(i => i.SubTotal);

        public List<OrderStatus> AllowedNextStatuses { get; set; } = new List<OrderStatus>();
        public bool IsTerminalStatus => OrderStatus == OrderStatus.Delivered || OrderStatus == OrderStatus.Cancelled;
    }
}

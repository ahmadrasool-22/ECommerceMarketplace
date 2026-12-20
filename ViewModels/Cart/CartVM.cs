namespace ECommerceMarketplace.ViewModels.Cart
{
    public class CartVM
    {
        public List<CartItemVM> Items { get; set; } = new List<CartItemVM>();

        public decimal TotalAmount => Items.Where(i => i.IsAvailable).Sum(i => i.Subtotal);
        public int TotalItemCount => Items.Sum(i => i.Quantity);
        public bool HasUnavailableItems => Items.Any(i => !i.IsAvailable);
        public bool IsEmpty => !Items.Any();
    }
}

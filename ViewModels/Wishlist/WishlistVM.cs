namespace ECommerceMarketplace.ViewModels.Wishlist
{
    public class WishlistVM
    {
        public List<WishlistItemVM> Items { get; set; } = new List<WishlistItemVM>();
        public bool IsEmpty => !Items.Any();
        public int TotalCount => Items.Count;
    }
}

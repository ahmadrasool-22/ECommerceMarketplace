namespace ECommerceMarketplace.ViewModels.Review
{
    public class ReviewItemVM
    {
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public string CustomerName { get; set; } = "Verified Customer";
        public DateTime CreatedAt { get; set; }
    }
}

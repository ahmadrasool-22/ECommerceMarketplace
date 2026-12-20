namespace ECommerceMarketplace.ViewModels.Product
{
    public class ProductCatalogVM
    {
        public List<ProductCatalogItemVM> Products { get; set; } = new List<ProductCatalogItemVM>();
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public string Sort { get; set; } = "newest";
        public List<ECommerceMarketplace.Models.Category> Categories { get; set; } = new List<ECommerceMarketplace.Models.Category>();
    }
}

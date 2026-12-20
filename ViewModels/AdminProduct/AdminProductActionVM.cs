using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.AdminProduct
{
    /// <summary>
    /// ViewModel for Admin Product actions (Remove/Restore).
    /// Carries strictly the ProductId from the client.
    /// </summary>
    public class AdminProductActionVM
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Product ID.")]
        public int ProductId { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.SellerRequest
{
    public class SellerRequestCreateVM
    {
        [Required(ErrorMessage = "Store name is required.")]
        [StringLength(100, ErrorMessage = "Store name cannot exceed 100 characters.")]
        [Display(Name = "Store Name")]
        public string StoreName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Store description is required.")]
        [StringLength(1000, ErrorMessage = "Store description cannot exceed 1000 characters.")]
        [Display(Name = "Store Description")]
        public string StoreDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Reason is required.")]
        [StringLength(1000, ErrorMessage = "Reason cannot exceed 1000 characters.")]
        [Display(Name = "Why do you want to become a seller?")]
        public string Reason { get; set; } = string.Empty;
    }
}

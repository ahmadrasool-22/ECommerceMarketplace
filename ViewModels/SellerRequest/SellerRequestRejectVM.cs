using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.SellerRequest
{
    public class SellerRequestRejectVM
    {
        [Required]
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Please provide feedback explaining the reason for rejection.")]
        [StringLength(500, ErrorMessage = "Feedback cannot exceed 500 characters.")]
        [Display(Name = "Admin Feedback")]
        public string AdminFeedback { get; set; } = string.Empty;
    }
}

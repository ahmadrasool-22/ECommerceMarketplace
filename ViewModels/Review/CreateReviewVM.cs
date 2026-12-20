using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.Review
{
    public class CreateReviewVM
    {
        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Please select a rating.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5 stars.")]
        public int Rating { get; set; } = 5;

        [Required(ErrorMessage = "Please write a comment.")]
        [StringLength(1000, MinimumLength = 3, ErrorMessage = "Comment must be between 3 and 1000 characters.")]
        [Display(Name = "Your Review")]
        public string Comment { get; set; } = string.Empty;
    }
}

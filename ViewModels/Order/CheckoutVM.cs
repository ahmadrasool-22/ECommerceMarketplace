using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.Order
{
    public class CheckoutVM
    {
        [Required(ErrorMessage = "Shipping address is required.")]
        [MaxLength(250, ErrorMessage = "Address cannot exceed 250 characters.")]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters.")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Postal code is required.")]
        [MaxLength(20, ErrorMessage = "Postal code cannot exceed 20 characters.")]
        [Display(Name = "Postal Code")]
        public string PostalCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [MaxLength(30, ErrorMessage = "Phone number cannot exceed 30 characters.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Notes cannot exceed 500 characters.")]
        [Display(Name = "Order Notes (Optional)")]
        public string? CustomerNotes { get; set; }
    }
}

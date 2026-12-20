using System.ComponentModel.DataAnnotations;

namespace ECommerceMarketplace.ViewModels.AdminUser
{
    /// <summary>
    /// ViewModel used for Activate/Suspend POST actions.
    /// Only the UserId is accepted from the client; the server decides the new IsActive state.
    /// </summary>
    public class UserActivationVM
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
    }
}

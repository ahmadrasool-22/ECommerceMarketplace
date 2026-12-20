using ECommerceMarketplace.Models;
using ECommerceMarketplace.ViewModels.SellerRequest;

namespace ECommerceMarketplace.Interfaces.Services
{
    public interface ISellerRequestService
    {
        Task<bool> HasPendingRequestAsync(string userId);
        Task<SellerRequest?> GetUserRequestAsync(string userId);
        Task<List<SellerRequest>> GetAllRequestsAsync();
        Task<(bool Success, string Message)> CreateRequestAsync(string userId, SellerRequestCreateVM model);
        Task<(bool Success, string Message)> ApproveRequestAsync(int requestId);
        Task<(bool Success, string Message)> RejectRequestAsync(int requestId, string? feedback);
    }
}

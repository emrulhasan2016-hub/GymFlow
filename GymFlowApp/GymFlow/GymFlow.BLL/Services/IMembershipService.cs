using GymFlow.BLL.DTOs;

namespace GymFlow.BLL.Services
{
    public interface IMembershipService
    {
        Task<MembershipDto> PurchaseAsync(int userId, PurchaseMembershipDto dto);
        Task<MembershipDto?> GetMyAsync(int userId);
        Task<bool> HasActiveMembership(int userId);
    }
}

using GymFlow.BLL.DTOs;

namespace GymFlow.BLL.Services
{
    public interface IPaymentService
    {
        // Internal use only -- called by MembershipService when a membership is purchased.
        // There is no public endpoint that creates a payment directly.
        Task RecordPayment(Guid membershipId, Guid userId, decimal amount);

        Task<List<PaymentDto>> GetMyPayments(Guid userId);
    }
}

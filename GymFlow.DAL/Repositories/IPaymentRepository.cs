using GymFlow.DAL.Model;

namespace GymFlow.DAL.Repositories
{
    public interface IPaymentRepository
    {
        Task<List<Payment>> GetForUser(Guid userId);
        Task CreatePayment(Payment payment);
    }
}

namespace GymFlow.BLL.Services
{
    public interface IPaymentService
    {
        Task RecordPaymentAsync(int membershipId, int userId, decimal amount);
    }
}

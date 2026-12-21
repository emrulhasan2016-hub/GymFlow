namespace GymFlow.BLL.Services
{
    // TEMPORARY STUB: Member C will replace this. No payment is saved yet.
    public class PaymentService : IPaymentService
    {
        public Task RecordPaymentAsync(int membershipId, int userId, decimal amount) => Task.CompletedTask;
    }
}

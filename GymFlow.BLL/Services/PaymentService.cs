using GymFlow.BLL.DTOs;
using GymFlow.BLL.Mapper;
using GymFlow.DAL.Model;
using GymFlow.DAL.Repositories;

namespace GymFlow.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public async Task RecordPayment(Guid membershipId, Guid userId, decimal amount)
        {
            var payment = new Payment
            {
                id = Guid.NewGuid(),
                MembershipId = membershipId,
                UserId = userId,
                amount = amount,
                status = "Paid",   // payment gateway is simulated
                transaction_ref = "TXN-" + Guid.NewGuid()
            };

            await _paymentRepository.CreatePayment(payment);
        }

        public async Task<List<PaymentDto>> GetMyPayments(Guid userId)
        {
            var payments = await _paymentRepository.GetForUser(userId);
            return MappingProfile.ToDtoList(payments);
        }
    }
}

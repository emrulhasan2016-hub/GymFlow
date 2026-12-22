using GymFlow.DAL.EF;
using GymFlow.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.DAL.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;
        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Payment>> GetForUser(Guid userId)
        {
            return await _context.Payments
                .Include(p => p.Membership)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.paid_at)
                .ToListAsync();
        }

        public async Task CreatePayment(Payment payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }
    }
}

using GymFlow.DAL.EF;
using GymFlow.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.DAL.Repositories
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly AppDbContext _db;
        public MembershipRepository(AppDbContext db) => _db = db;

        public Task<Membership?> GetLatestForUserAsync(int userId) =>
            _db.Memberships.Where(m => m.UserId == userId)
                .OrderByDescending(m => m.EndDate).FirstOrDefaultAsync();

        public Task<Membership?> GetCurrentForUserAsync(int userId)
        {
            var now = DateTime.UtcNow;
            return _db.Memberships.FirstOrDefaultAsync(m =>
                m.UserId == userId && m.StartDate <= now && m.EndDate > now);
        }

        public async Task AddAsync(Membership membership)
        {
            _db.Memberships.Add(membership);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Membership membership)
        {
            _db.Memberships.Update(membership);
            await _db.SaveChangesAsync();
        }

        public async Task ExecuteInTransactionAsync(Func<Task> work)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();
            await work();
            await transaction.CommitAsync();
        }
    }
}

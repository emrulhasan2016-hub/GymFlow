using GymFlow.DAL.EF;
using GymFlow.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace GymFlow.DAL.Repositories
{
    public class ProgressLogRepository : IProgressLogRepository
    {
        private readonly AppDbContext _context;
        public ProgressLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProgressLog>> GetForMember(Guid memberId)
        {
            return await _context.ProgressLogs
                .Where(p => p.MemberId == memberId)
                .OrderBy(p => p.log_date)
                .ToListAsync();
        }

        public async Task CreateLog(ProgressLog log)
        {
            await _context.ProgressLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}

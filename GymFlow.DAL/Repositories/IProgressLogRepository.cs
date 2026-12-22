using GymFlow.DAL.Model;

namespace GymFlow.DAL.Repositories
{
    public interface IProgressLogRepository
    {
        Task<List<ProgressLog>> GetForMember(Guid memberId);
        Task CreateLog(ProgressLog log);
    }
}

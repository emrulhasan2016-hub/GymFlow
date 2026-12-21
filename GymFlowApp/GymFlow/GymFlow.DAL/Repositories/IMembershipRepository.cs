using GymFlow.DAL.Model;

namespace GymFlow.DAL.Repositories
{
    public interface IMembershipRepository
    {
        Task<Membership?> GetLatestForUserAsync(int userId);
        Task<Membership?> GetCurrentForUserAsync(int userId);
        Task AddAsync(Membership membership);
        Task UpdateAsync(Membership membership);
        Task ExecuteInTransactionAsync(Func<Task> work);
    }
}

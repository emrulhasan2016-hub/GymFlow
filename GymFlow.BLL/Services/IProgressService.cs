using GymFlow.BLL.DTOs;

namespace GymFlow.BLL.Services
{
    public interface IProgressService
    {
        Task<ProgressDto> AddLog(Guid memberId, CreateProgressDto dto);
        Task<List<ProgressDto>> GetHistory(Guid memberId);
        Task<ProgressSummaryDto> GetSummary(Guid memberId);
    }
}

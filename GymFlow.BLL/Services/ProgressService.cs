using GymFlow.BLL.DTOs;
using GymFlow.BLL.Helpers;
using GymFlow.BLL.Mapper;
using GymFlow.DAL.Model;
using GymFlow.DAL.Repositories;

namespace GymFlow.BLL.Services
{
    public class ProgressService : IProgressService
    {
        private readonly IProgressLogRepository _progressRepository;
        private readonly IClassBookingRepository _bookingRepository;

        public ProgressService(IProgressLogRepository progressRepository, IClassBookingRepository bookingRepository)
        {
            _progressRepository = progressRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<ProgressDto> AddLog(Guid memberId, CreateProgressDto dto)
        {
            var bmi = BmiCalculator.Calculate(dto.weight_kg, dto.height_cm);
            var category = BmiCalculator.Categorize(bmi);

            var log = new ProgressLog
            {
                id = Guid.NewGuid(),
                MemberId = memberId,
                log_date = dto.log_date,
                weight_kg = dto.weight_kg,
                height_cm = dto.height_cm,
                bmi = bmi,
                bmi_category = category,
                notes = dto.notes
            };

            await _progressRepository.CreateLog(log);
            return MappingProfile.ToDto(log);
        }

        public async Task<List<ProgressDto>> GetHistory(Guid memberId)
        {
            var logs = await _progressRepository.GetForMember(memberId);
            return MappingProfile.ToDtoList(logs);
        }

        public async Task<ProgressSummaryDto> GetSummary(Guid memberId)
        {
            var logs = await _progressRepository.GetForMember(memberId);
            var attended = await _bookingRepository.CountPastAttended(memberId);

            if (logs.Count == 0)
            {
                return new ProgressSummaryDto
                {
                    total_classes_attended = attended
                };
            }

            var first = logs.First();
            var latest = logs.Last();

            return new ProgressSummaryDto
            {
                first_weight_kg = first.weight_kg,
                latest_weight_kg = latest.weight_kg,
                weight_change_kg = latest.weight_kg - first.weight_kg,
                latest_bmi = latest.bmi,
                latest_bmi_category = latest.bmi_category,
                total_classes_attended = attended
            };
        }
    }
}

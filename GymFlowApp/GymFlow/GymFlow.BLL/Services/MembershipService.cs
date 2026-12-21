using AutoMapper;
using GymFlow.BLL.DTOs;
using GymFlow.BLL.Helpers;
using GymFlow.DAL.Model;
using GymFlow.DAL.Repositories;

namespace GymFlow.BLL.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository _memberships;
        private readonly IPaymentService _payments;
        private readonly IMapper _mapper;

        public MembershipService(IMembershipRepository memberships, IPaymentService payments, IMapper mapper)
        {
            _memberships = memberships;
            _payments = payments;
            _mapper = mapper;
        }

        public async Task<MembershipDto> PurchaseAsync(int userId, PurchaseMembershipDto dto)
        {
            var planType = dto.PlanType ?? throw new AppException(400, "PlanType is required.");
            var plan = PlanCatalog.Get(planType);
            var latest = await _memberships.GetLatestForUserAsync(userId);
            var start = latest != null && latest.EndDate > DateTime.UtcNow ? latest.EndDate : DateTime.UtcNow;

            var membership = new Membership
            {
                UserId = userId,
                PlanType = planType,
                Price = plan.Price,
                StartDate = start,
                EndDate = start.AddDays(plan.Days)
            };

            await _memberships.ExecuteInTransactionAsync(async () =>
            {
                await _memberships.AddAsync(membership);
                await _payments.RecordPaymentAsync(membership.Id, userId, membership.Price);
            });
            return _mapper.Map<MembershipDto>(membership);
        }

        public async Task<MembershipDto?> GetMyAsync(int userId)
        {
            var membership = await _memberships.GetCurrentForUserAsync(userId)
                ?? await _memberships.GetLatestForUserAsync(userId);
            if (membership == null) return null;

            if (membership.EndDate <= DateTime.UtcNow && membership.Status == MembershipStatus.Active)
            {
                membership.Status = MembershipStatus.Expired;
                await _memberships.UpdateAsync(membership);
            }
            return _mapper.Map<MembershipDto>(membership);
        }

        public async Task<bool> HasActiveMembership(int userId) =>
            await _memberships.GetCurrentForUserAsync(userId) != null;
    }
}

using GymFlow.DAL.Model;

namespace GymFlow.BLL.Helpers
{
    public static class PlanCatalog
    {
        public static (decimal Price, int Days) Get(PlanType plan) => plan switch
        {
            PlanType.Monthly => (1000m, 30),
            PlanType.Quarterly => (2700m, 90),
            PlanType.Yearly => (10000m, 365),
            _ => throw new AppException(400, "Invalid plan type.")
        };
    }
}

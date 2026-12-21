namespace GymFlow.BLL.DTOs
{
    public class MembershipDto
    {
        public int Id { get; set; }
        public string PlanType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime PurchasedAt { get; set; }
        public int DaysRemaining { get; set; }
    }
}

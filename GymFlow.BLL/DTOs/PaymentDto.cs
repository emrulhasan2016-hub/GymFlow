namespace GymFlow.BLL.DTOs
{
    public class PaymentDto
    {
        public Guid id { get; set; }
        public Guid membership_id { get; set; }
        public decimal amount { get; set; }
        public string status { get; set; }
        public string transaction_ref { get; set; }
        public DateTime paid_at { get; set; }
    }
}

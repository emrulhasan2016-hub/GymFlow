namespace GymFlow.BLL.DTOs
{
    public class ProgressDto
    {
        public Guid id { get; set; }
        public DateTime log_date { get; set; }
        public decimal weight_kg { get; set; }
        public decimal height_cm { get; set; }
        public decimal bmi { get; set; }
        public string bmi_category { get; set; }
        public string? notes { get; set; }
    }
}

namespace GymFlow.BLL.DTOs
{
    public class ProgressSummaryDto
    {
        public decimal first_weight_kg { get; set; }
        public decimal latest_weight_kg { get; set; }
        public decimal weight_change_kg { get; set; }
        public decimal latest_bmi { get; set; }
        public string? latest_bmi_category { get; set; }
        public int total_classes_attended { get; set; }
    }
}

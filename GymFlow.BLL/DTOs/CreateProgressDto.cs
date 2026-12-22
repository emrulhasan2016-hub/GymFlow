using System.ComponentModel.DataAnnotations;

namespace GymFlow.BLL.DTOs
{
    public class CreateProgressDto
    {
        [Required(ErrorMessage = "Log date is required")]
        public DateTime log_date { get; set; }

        [Range(20, 400, ErrorMessage = "Weight must be between 20 and 400 kg")]
        public decimal weight_kg { get; set; }

        [Range(100, 250, ErrorMessage = "Height must be between 100 and 250 cm")]
        public decimal height_cm { get; set; }

        public string? notes { get; set; }
    }
}

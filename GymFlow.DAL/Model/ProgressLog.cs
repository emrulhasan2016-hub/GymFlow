using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymFlow.DAL.Model
{
    [Table("progress_logs")]
    public class ProgressLog
    {
        [Key]
        public Guid id { get; set; }

        [Required]
        public Guid MemberId { get; set; }
        public User? Member { get; set; }

        public DateTime log_date { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal weight_kg { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal height_cm { get; set; }

        [Column(TypeName = "decimal(4,2)")]
        public decimal bmi { get; set; }

        public string bmi_category { get; set; }   // Underweight / Normal / Overweight / Obese

        public string? notes { get; set; }
        public DateTime created_at { get; set; } = DateTime.UtcNow;
    }
}

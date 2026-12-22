using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymFlow.DAL.Model
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        public Guid id { get; set; }

        [Required]
        public Guid MembershipId { get; set; }
        public Membership? Membership { get; set; }

        [Required]
        public Guid UserId { get; set; }
        public User? User { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal amount { get; set; }

        [Required]
        public string status { get; set; }   // "Paid" or "Failed"

        public string transaction_ref { get; set; }
        public DateTime paid_at { get; set; } = DateTime.UtcNow;
    }
}

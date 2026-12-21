using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymFlow.DAL.Model
{
    public enum PlanType
    {
        Monthly = 1,
        Quarterly = 2,
        Yearly = 3
    }

    public enum MembershipStatus
    {
        Active = 1,
        Expired = 2
    }

    [Table("Memberships")]
    public class Membership
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        public PlanType PlanType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public MembershipStatus Status { get; set; } = MembershipStatus.Active;

        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }
}
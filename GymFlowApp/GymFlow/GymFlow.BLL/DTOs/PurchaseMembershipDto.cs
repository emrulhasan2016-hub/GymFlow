using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using GymFlow.DAL.Model;

namespace GymFlow.BLL.DTOs
{
    public class PurchaseMembershipDto
    {
        [Required]
        [EnumDataType(typeof(PlanType))]
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public PlanType? PlanType { get; set; }
    }
}

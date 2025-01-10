using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models
{
    [Table("RenovationPlans")]
    public class RenovationPlan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RenovationPlanId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [ForeignKey(nameof(RenovationNeed))]
        public int RenovationNeedId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual RenovationNeed? RenovationNeed { get; set; }


    }
}

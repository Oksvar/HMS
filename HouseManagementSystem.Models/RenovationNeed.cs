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
    [Table("RenovationNeeds")]
    public class RenovationNeed
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RenovationNeedId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Cost { get; set; }
        public int Priority { get; set; }
        public DateOnly DeadLine { get; set; }


        [ForeignKey(nameof(Houses))]
        public int Houseid { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? Houses { get; set; }


        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWork>? MaintenanceWorks { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<RenovationPlan>? RenovationPlans { get; set; }
    }
}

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
    [Table("Problems")]
    public class Problem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProblemId { get; set; }
        public int Priority { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }


        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }


        [ForeignKey(nameof(ProblemType))]
        public int ProblemTypeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual ProblemType? ProblemType { get; set; }


        [ForeignKey(nameof(Tenant))]
        public int CreatorId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Tenant? Tenant { get; set; }


        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWork>? MaintenanceWorks { get; set; }
    }
}

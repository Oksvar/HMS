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


        [ForeignKey(nameof(Houses))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? Houses { get; set; }


        [ForeignKey(nameof(ProblemTypes))]
        public int ProblemTypeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual ProblemType? ProblemTypes { get; set; }


        [ForeignKey(nameof(Tenants))]
        public int CreatorId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Tenant? Tenants { get; set; }


        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWork>? Maintenance_Works { get; set; }
    }
}

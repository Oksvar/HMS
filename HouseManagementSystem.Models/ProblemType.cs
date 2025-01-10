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
    [Table("ProblemTypes")]
    public class ProblemType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProblemTypeId { get; set; }
        public int DefaultPriority { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<ProblemTypeQualification>? ProblemTypeQualifications { get; set; } 

        [JsonIgnore, NotMapped]
        public virtual ICollection<ProblemTypeRequiredInformationType>? ProblemTypeRequiredInformationTypes { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<Problem>? Problems { get; set; }
    }
}

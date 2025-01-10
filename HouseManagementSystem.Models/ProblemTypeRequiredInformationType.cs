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
    public class ProblemTypeRequiredInformationType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProblemTypeRequiredInformationTypeId { get; set; }


        [ForeignKey(nameof(ProblemType))]
        public int ProblemTypeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual ProblemType? ProblemType { get; set; }


        [ForeignKey(nameof(RequiredInformationType))]
        public int RequiredInformationTypeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual RequiredInformationType? RequiredInformationType { get; set; }
    }
}

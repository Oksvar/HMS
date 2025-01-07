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


        [ForeignKey(nameof(ProblemTypes))]
        public int ProblemTypeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual ProblemType? ProblemTypes { get; set; }


        [ForeignKey(nameof(RequiredInformationTypes))]
        public int RequiredInformationId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual RequiredInformationType? RequiredInformationTypes { get; set; }
    }
}

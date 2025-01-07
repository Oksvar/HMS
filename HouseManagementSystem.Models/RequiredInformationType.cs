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
    [Table("RequiredInformationTypes")]
    public class RequiredInformationType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequiredInformationTypeId { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<ProblemTypeRequiredInformationType>? ProblemTypeRequiredInformationTypes { get; set; }
    }
}

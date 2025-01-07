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
    public class ProblemTypeQualification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProblemTypeQualificationId { get; set; }


        [ForeignKey(nameof(Qualifications))]
        public int QualificationId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Qualification? Qualifications { get; set; }
        
        
        [ForeignKey(nameof(ProblemTypes))]
        public int ProblemTypeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual ProblemType? ProblemTypes { get; set; }
    }
}

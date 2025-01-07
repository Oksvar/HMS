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
    [Table("Qualifications")]
    public class Qualification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int QualificationId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<ProblemTypeQualification>? ProblemTypeQualifications { get; set; }


        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceContactQualification>? MaintenanceContactQualifications { get; set; }
    }
}

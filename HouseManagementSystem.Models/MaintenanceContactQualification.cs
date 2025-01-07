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
    public class MaintenanceContactQualification
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaintananceContactQualificationId { get; set; }


        [ForeignKey(nameof(Qualifications))]
        public int QualificationId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Qualification? Qualifications { get; set; }


        [ForeignKey(nameof(MaintenanceContacts))]
        public int MaintenanceContactId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual MaintenanceContact? MaintenanceContacts { get; set; }
    }
}

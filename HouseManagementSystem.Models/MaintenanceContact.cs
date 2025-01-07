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
    [Table("MaintenanceContacts")]
    public class MaintenanceContact
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ContactId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Comment { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceContactQualification>? MaintenanceContactQualifications { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWork>? MaintenanceWorks { get; set; }
    }
}

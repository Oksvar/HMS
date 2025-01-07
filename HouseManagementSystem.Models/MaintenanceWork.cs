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
    [Table("MaintenanceWorks")]
    public class MaintenanceWork
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WorkId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime EndDate { get; set; }


        [ForeignKey(nameof(Equipments))]
        public int EquipmentId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Equipment? Equipments { get; set; }


        [ForeignKey(nameof(Problems))]
        public int ProblemId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Problem? Problems { get; set; }


        [ForeignKey(nameof(MaintenanceContacts))]
        public int MaintenanceContactId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual MaintenanceContact? MaintenanceContacts { get; set; }


        [ForeignKey(nameof(RenovationNeeds))]
        public int RenovationNeedId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual RenovationNeed? RenovationNeeds { get; set; }
    }
}

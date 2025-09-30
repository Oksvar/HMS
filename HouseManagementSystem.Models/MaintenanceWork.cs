using HouseManagementSystem.Models.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Models
{
    [Table("MaintenanceWorks")]
    public class MaintenanceWork
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int WorkId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public WorkStatus Status { get; set; }

        [ForeignKey(nameof(Equipment))]
        public int? EquipmentId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Equipment? Equipment { get; set; }


        [ForeignKey(nameof(Problem))]
        public int? ProblemId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Problem? Problem { get; set; }


        [ForeignKey(nameof(MaintenanceContact))]
        public int? MaintenanceContactId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual MaintenanceContact? MaintenanceContact { get; set; }


        [ForeignKey(nameof(RenovationNeed))]
        public int? RenovationNeedId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual RenovationNeed? RenovationNeed { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWorkHouse>? MaintenanceWorkHouses { get; set; }

    }
}

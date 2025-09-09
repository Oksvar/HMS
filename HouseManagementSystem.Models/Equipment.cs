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
    [Table("Equipments")]
    public class Equipment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EquipmentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SerialNumber { get; set; }
        public int MaintenancePeriodInDays { get; set; }
        public DateTime? LastChecked { get; set; }


        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }


        [ForeignKey(nameof(Floor))]
        public int? FloorId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Floor? Floor { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWork>? MaintenanceWorks { get; set; }
    }
}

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
        public DateOnly LastChecked { get; set; }


        [ForeignKey(nameof(Houses))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? Houses { get; set; }


        [ForeignKey(nameof(Floors))]
        public int? FloorId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Floor? Floors { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWork>? Maintenance_Works { get; set; }
    }
}

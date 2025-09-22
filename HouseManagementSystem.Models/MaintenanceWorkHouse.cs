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
    public class MaintenanceWorkHouse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MaintananceWorkHouseId { get; set; }


        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }


        [ForeignKey(nameof(MaintenanceWork))]
        public int MaintenanceWorkId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual MaintenanceWork? MaintenanceWork { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models
{
    [Table("Houses")]
    public class House
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HouseId { get; set; }
        public string Address { get; set; }

        public string HRSZ { get; set; }
        [JsonIgnore, NotMapped]
        public virtual ICollection<Equipment>? Equipments { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<Floor>? Floors { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<Flat>? Flats { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<HouseKeeper>? HouseKeepers { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<HouseRepresentative>? HouseRepresentatives { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<Problem>? Problems { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<RenovationNeed>? RenovationNeeds { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<HouseDocument>? HouseDocuments{ get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<MaintenanceWorkHouse>? MaintenanceWorkHouses { get; set; }


    }
}
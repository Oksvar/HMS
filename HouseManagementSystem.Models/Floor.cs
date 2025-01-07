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
    [Table("Floors")]
    public class Floor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FloorId { get; set; }
        public string Staircase {  get; set; }
        public int FloorNumber { get; set; }


        [ForeignKey(nameof(Houses))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? Houses { get; set; }


        [JsonIgnore, NotMapped]
        public virtual ICollection<Flat>? Flats { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<Equipment>? Equipments { get; set; }
    }
}

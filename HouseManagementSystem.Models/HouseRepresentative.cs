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
    public class HouseRepresentative
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HouseRepId { get; set; }


        [ForeignKey(nameof(Representatives))]
        public int RepresentativeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Representative? Representatives { get; set; }


        [ForeignKey(nameof(Houses))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? Houses { get; set; }
    }
}

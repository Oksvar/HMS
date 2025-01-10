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


        [ForeignKey(nameof(Representative))]
        public int RepresentativeId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Representative? Representative { get; set; }


        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }
    }
}

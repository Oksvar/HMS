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
    public class HouseKeeper
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HouseKeeperId { get; set; }


        [ForeignKey(nameof(Keepers))]
        public int KeeperId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Keeper? Keepers { get; set; }


        [ForeignKey(nameof(Houses))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? Houses { get; set; }
    }
}

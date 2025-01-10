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


        [ForeignKey(nameof(Keeper))]
        public int KeeperId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Keeper? Keeper { get; set; }


        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }
    }
}

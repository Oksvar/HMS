using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace HouseManagementSystem.Models
{
    [Table("Flats")]
    public class Flat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FlatId { get; set; }
        public int FlatNo { get; set; }
        public int Size { get; set; }
        public int CommonCost { get; set; }
        public bool IsWaterMetric { get; set; }
        public bool IsHeatingMetric { get; set; }
        public bool IsGasMetric { get; set; }


        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }


        [ForeignKey(nameof(Floor))]
        public int FloorId { get; set; }

        //[ForeignKey(nameof(Owner))]
        public int OwnerId { get; set; }

        [JsonIgnore, NotMapped]
        public virtual Floor? Floor { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<FlatTenant>? FlatTenants { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<FlatDocument>? FlatDocuments { get; set; }

        //[JsonIgnore, NotMapped]
        //public virtual Tenant Owner { get; set; }
    }
}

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
        public string Staircase { get; set; }
        public int NumberOfFloors { get; set; } 
        public int Size { get; set; }
        public int CommanCost { get; set; }
        public bool IsWaterMetric { get; set; }
        public bool IsHeatingMetric { get; set; }
        public bool IsGasMetric { get; set; }


        [ForeignKey(nameof(House))]
        public int Houseid { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House? House { get; set; }


        [ForeignKey(nameof(Floors))]
        public int Floorid { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Floor? Floors { get; set; }

        //[ForeignKey(nameof(Tenant))]
        //public int ownerId { get; set; }
        //[JsonIgnore, NotMapped]
        //public virtual Tenant? Tenant { get; set; }


        [JsonIgnore, NotMapped]
        public virtual ICollection<FlatTenant>? FlatTenants { get; set; }
    }
}

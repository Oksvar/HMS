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
        // public Document FoundationLetter { get; set; } how to create document type? Isnt it better to creat separate model for documents?
        //So we will be able to describe it( file name, type, size, location
        // public Document SzMSz {get; set; }
        //[ForeignKey(nameof(HouseType))]
        //public int houseTypeid { get; set; }
        //[JsonIgnore, NotMapped]
        //public virtual HouseTypeModels? HouseType { get; set; }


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
    }
}
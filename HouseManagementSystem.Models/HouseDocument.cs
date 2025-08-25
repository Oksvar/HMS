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
    public class HouseDocument
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HouseDocumentId { get; set; }

        [ForeignKey(nameof(House))]
        public int HouseId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual House House { get; set; }

        [ForeignKey(nameof(DocumentS))]
        public int DocumentId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual DocumentS Document { get; set; }
    }
}

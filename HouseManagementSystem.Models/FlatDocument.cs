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
    public class FlatDocument
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FlatDocumentId { get; set; }

        [ForeignKey(nameof(Flat))]
        public int FlatId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Flat Flat { get; set; }

        [ForeignKey(nameof(DocumentS))]
        public int DocumentId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual DocumentS Document { get; set; }
    }
}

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
    [Table("Document")]
   public class DocumentS
   {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DocumentId { get; set; }

        [MaxLength(100)]
        public string FileName { get; set; }

       // public string StoredfileName { get; set; }

        [MaxLength(100)]
        public string ContentType { get; set; }

        public long FileSize { get; set; }
        [MaxLength]
        public byte[] Data { get; set; }

        public DateTime? CreatedAt { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<HouseDocument>? HouseDocuments { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<FlatDocument>? FlatDocuments { get; set; }
    }
}

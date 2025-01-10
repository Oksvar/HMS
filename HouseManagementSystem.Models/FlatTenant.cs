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
    [Table("FlatTenants")]
    public class FlatTenant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FlatTenantId { get; set; }


        [ForeignKey(nameof(Tenant))]
        public int TenantId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Tenant? Tenant { get; set; }


        [ForeignKey(nameof(Flat))]
        public int FlatId { get; set; }
        [JsonIgnore, NotMapped]
        public virtual Flat? Flat { get; set; }

        
    }
}

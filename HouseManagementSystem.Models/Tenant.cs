using HouseManagementSystem.Models.Intetface;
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
    [Table("Tenants")]
    public class Tenant
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int tenantId { get; set; }
        public string Name { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Comment { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<FlatTenant>? FlatTenants { get; set; }

        [JsonIgnore, NotMapped]
        public virtual ICollection<Problem>? Problems { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models.DTO
{
    public class MaintenanceContactInfoDTO
    {
        public int ContactId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<Qualification> Qualifications { get; set; } = new();
        public List<MaintenanceWorkDTO> WorkHistory { get; set; } = new();

    }
}

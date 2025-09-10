using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models.DTO
{
    public class ActiveProblemsDTO
    {
        public int ProblemId { get; set; }
        public int Priority { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public int ProblemTypeId { get; set; }
        public string CreatorName { get; set; } = string.Empty;
        public string HouseAddress { get; set; } = string.Empty;
    }
}

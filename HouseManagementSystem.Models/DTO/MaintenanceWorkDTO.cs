using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Models.DTO
{
    public class MaintenanceWorkDTO
    {
        public int WorkId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public int? ProblemId { get; set; }
        public string ProblemTitle { get; set; } = string.Empty;
        public int? ContactId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public int? RenovationNeedId { get; set; }
        public string RenovationName { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public WorkStatus IsCompleted { get; set; }
    }
    
}

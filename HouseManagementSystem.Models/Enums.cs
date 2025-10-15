using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Models
{
    public class Enums
    {
        public enum WorkStatus
        {
            Pending, InProgress, Completed
        }
        public enum RoleType
        {
            Tenant, Keeper, Representative
        }
    }
}

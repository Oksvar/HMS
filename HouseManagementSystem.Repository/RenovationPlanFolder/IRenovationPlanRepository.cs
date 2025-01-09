using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RenovationPlanFolder
{
    public interface IRenovationPlanRepository : IRepository<RenovationPlan>
    {
        void addRenovationPlan(RenovationPlan renovationPlan);
        void deleteRenovationPlan(int id);
        void updateRenovationPlan(int id, string name, string description);
    }
}

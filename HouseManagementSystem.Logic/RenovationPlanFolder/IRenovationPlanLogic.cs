using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RenovationPlanFolder
{
    public interface IRenovationPlanLogic
    {
        void addRenovationPlan(RenovationPlan renovationPlan);
        void deleteRenovationPlan(int id);
        void updateRenovationPlan(int id, string name, string description);
        RenovationPlan getRenovationPlanById(int id);
        IList<RenovationPlan> getRenovationPlans();
    }
}

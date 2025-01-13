using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RenovationNeedFolder
{
    public interface IRenovationNeedLogic
    {
        void addRenovationNeed(RenovationNeed renovationNeed);
        void deleteRenovationNeed(int id);
        void updateRenovationNeed(int id, string name, string description, int cost, int priority, DateOnly deadline);
        RenovationNeed getRenovationNeedById(int id);
        IList<RenovationNeed> getRenovationNeeds();
        IList<RenovationPlan> GetRenovationPlansOfNeed(int renovationNeedId);
    }
}

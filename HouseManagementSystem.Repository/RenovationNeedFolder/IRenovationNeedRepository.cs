using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RenovationNeedFolder
{
    public interface IRenovationNeedRepository : IRepository<RenovationNeed>
    {
        void addRenovationNeed(RenovationNeed renovationNeed);
        void deleteRenovationNeed(int id);
        void updateRenovationNeed(int id, string name, string description, int cost, int priority, DateOnly deadline);
    }
}

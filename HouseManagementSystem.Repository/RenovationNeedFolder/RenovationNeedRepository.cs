using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RenovationNeedFolder
{
    public class RenovationNeedRepository : Repository<RenovationNeed>, IRenovationNeedRepository
    {
        public RenovationNeedRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addRenovationNeed(RenovationNeed renovationNeed)
        {
            dBContextManagement.RenovationNeeds.Add(renovationNeed);
            dBContextManagement.SaveChanges();
        }

        public void deleteRenovationNeed(int id)
        {
            dBContextManagement.RenovationNeeds.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override RenovationNeed GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.RenovationNeedId == id);
        }

        public void updateRenovationNeed(int id, string name, string description, int cost, int priority, DateTime deadline)
        {
            var renovationNeed = GetOne(id);

            renovationNeed.Name = name;
            renovationNeed.Description = description;
            renovationNeed.Cost = cost;
            renovationNeed.Priority = priority;
            renovationNeed.DeadLine = deadline;
            dBContextManagement.SaveChanges();
        }
    }
}

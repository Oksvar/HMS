using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RenovationPlanFolder
{
    public class RenovationPlanRepository : Repository<RenovationPlan>, IRenovationPlanRepository
    {
        public RenovationPlanRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addRenovationPlan(RenovationPlan renovationPlan)
        {
            dBContextManagement.RenovationPlans.Add(renovationPlan);
            dBContextManagement.SaveChanges();
        }

        public void deleteRenovationPlan(int id)
        {
            dBContextManagement.RenovationPlans.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override RenovationPlan GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.RenovationPlanId == id);
        }

        public void updateRenovationPlan(int id, string name, string description)
        {
            var renovationPlan = GetOne(id);

            renovationPlan.Name = name;
            renovationPlan.Description = description;
            dBContextManagement.SaveChanges();
        }
    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.RenovationPlanFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RenovationPlanFolder
{
    public class RenovationPlanLogic : IRenovationPlanLogic
    {
        IRenovationPlanRepository repository;

        public RenovationPlanLogic(IRenovationPlanRepository repository)
        {
            this.repository = repository;
        }
        public void addRenovationPlan(RenovationPlan renovationPlan)
        {
            repository.addRenovationPlan(renovationPlan);
        }

        public void deleteRenovationPlan(int id)
        {
            repository.deleteRenovationPlan(id);
        }

        public RenovationPlan getRenovationPlanById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<RenovationPlan> getRenovationPlans()
        {
            return repository.GetAll().ToList();
        }

        public void updateRenovationPlan(int id, string name, string description)
        {
            repository.updateRenovationPlan(id, name, description);
        }
    }
}

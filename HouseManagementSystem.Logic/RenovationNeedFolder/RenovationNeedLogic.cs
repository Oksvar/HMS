using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.RenovationNeedFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RenovationNeedFolder
{
    public class RenovationNeedLogic : IRenovationNeedLogic
    {
        IRenovationNeedRepository repository;

        public RenovationNeedLogic(IRenovationNeedRepository renovationNeedRepository)
        {
          this.repository = renovationNeedRepository;      
        }
        public void addRenovationNeed(RenovationNeed renovationNeed)
        {
            repository.addRenovationNeed(renovationNeed);
        }

        public void deleteRenovationNeed(int id)
        {
            repository.deleteRenovationNeed(id);
        }

        public RenovationNeed getRenovationNeedById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<RenovationNeed> getRenovationNeeds()
        {
            return repository.GetAll().ToList();
        }

        public void updateRenovationNeed(int id, string name, string description, int cost, int priority, DateOnly deadline)
        {
            repository.updateRenovationNeed(id, name, description, cost, priority, deadline);
        }
    }
}

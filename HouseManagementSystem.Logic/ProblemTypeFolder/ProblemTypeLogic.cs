using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.ProblemTypeFolder
{
    public class ProblemTypeLogic : IProblemTypeLogic
    {
        IProblemTypeRepository repository;
        public ProblemTypeLogic(IProblemTypeRepository repository)
        {
              this.repository = repository;  
        }
        public void addProblemType(ProblemType problemType)
        {
            repository.addProblemType(problemType);
        }

        public void deleteProblemType(int id)
        {
           repository.deleteProblemType(id);
        }

        public ProblemType getProblemTypeById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<ProblemType> getProblemTypes()
        {
            return repository.GetAll().ToList();
        }

        public void updateProblemType(int id, int defaultPriority)
        {
           repository.updateProblemType(id, defaultPriority);
        }
    }
}

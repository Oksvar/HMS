using HouseManagementSystem.Logic.ProblemLogic;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.ProblemFolder
{
    public class ProblemLogic : IProblemLogic
    {
        IProblemRepository repository;
        public ProblemLogic(IProblemRepository repository)
        {
          this.repository = repository;
        }
        public void addProblem(Problem problem)
        {
            repository.addProblem(problem);
        }

        public void deleteProblem(int id)
        {
            repository.deleteProblem(id);
        }

        public Problem getProblemById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Problem> getProblems()
        {
            return repository.GetAll().ToList();
        }

        public void updateProblem(int id, int priority, string title, string description)
        {
            repository.updateProblem(id, priority, title, description);
        }
    }
}

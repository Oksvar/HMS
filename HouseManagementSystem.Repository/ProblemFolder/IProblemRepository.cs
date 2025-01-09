using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemFolder
{
    public interface IProblemRepository : IRepository<Problem>
    {
        void addProblem(Problem problem);
        void deleteProblem(int id);
        void updateProblem(int id, int priority,string title, string description);
    }
}

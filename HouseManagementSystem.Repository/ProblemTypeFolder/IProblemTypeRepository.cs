using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemTypeFolder
{
    public interface IProblemTypeRepository : IRepository<ProblemType>
    {
        void addProblemType(ProblemType problemType);
        void deleteProblemType(int id);
        void updateProblemType(int id, int defaultPriority);
    }
}

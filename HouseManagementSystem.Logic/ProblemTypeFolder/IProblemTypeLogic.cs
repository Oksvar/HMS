using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.ProblemTypeFolder
{
    public interface IProblemTypeLogic
    {
        void addProblemType(ProblemType problemType);

        void deleteProblemType(int id);
        void updateProblemType(int id, int defaultPriority);
        ProblemType getProblemTypeById(int id);
        IList<ProblemType> getProblemTypes();
        IList<Qualification> getQualificationByproblemTypeId(int id);
    }
}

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
        IList<Problem> GetProblemsOfproblemType(int id);
        IList<RequiredInformationType> RItOfProblemType(int id);
        void addQualificationToProblemType(int problemTypeId, int qualificationId);
        void deleteQualificationToProblemType(int problemTypeId, int qualificationId);
        void addRequerdInformationTypeToProblemType(int problemTypeId, int requiredInformationTypeId);
        void deleteRequerdInformationTypeToProblemType(int problemTypeId, int requiredInformationTypeId);

    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.ProblemLogic
{
    public interface IProblemLogic
    {
        void addProblem(Problem problem);

        void deleteProblem(int id);
        void updateProblem(int id, int priority, string title, string description);
        Problem getProblemById(int id);
        IList<Problem> getProblems();
        Task<IList<ActiveProblemsDTO>> GetProblemsClearInfoByHouseId(int houseId);

        Task<ProblemDetailsDTO> GetDetailsByProblemId(int problemId);
    }
}

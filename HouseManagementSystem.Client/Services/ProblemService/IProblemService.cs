using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.ProblemService
{
    public interface IProblemService
    {
        List<Problem> Problems { get; set; }
        Task<Problem> GetOneProblem(int id);

        Task<ProblemDetailsDTO> GetProblemDetailsDTO(int id);
    }
}

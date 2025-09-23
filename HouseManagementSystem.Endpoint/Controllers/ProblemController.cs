using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.ProblemLogic;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProblemController : Controller
    {
        IProblemLogic problemLogic;
        IHubContext<SignalRHub> hubContext;

        public ProblemController(IProblemLogic problemLogic, IHubContext<SignalRHub> hubContext)
        {
            this.problemLogic = problemLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<Problem> GetProblems()
        {
            return problemLogic.getProblems();
        }

        [HttpGet("{id}")]
        public Problem GetById(int id)
        {
            return problemLogic.getProblemById(id);
        }
        [HttpPost]
        public void addProblem([FromBody] Problem problem)
        {
            problemLogic.addProblem(problem);
            hubContext.Clients.All.SendAsync("ProblemAdded", problem);
        }
        [HttpDelete("{id}")]
        public void deleteProblem(int id)
        {
            problemLogic.deleteProblem(id);
            hubContext.Clients.All.SendAsync("ProblemDeleted", id);
        }
        [HttpPut]
        public void updateProblem([FromBody] Problem problem)
        {
            problemLogic.updateProblem(problem.ProblemId,problem.Priority, problem.Title, problem.Description);
            hubContext.Clients.All.SendAsync("ProblemUpdated");
        }
        [HttpGet("{houseid}/ActiveHouseProblems")]
        public  async Task<ActionResult<IList<ActiveProblemsDTO>>> GetProblemsByHouseId(int houseid)
        {
            var result = await problemLogic.GetProblemsClearInfoByHouseId(houseid);
            return Ok(result);
        }
        [HttpGet("{problemid}/ProblemDetails")]
        public async Task<ActionResult<IList<ProblemDetailsDTO>>> GetDeatailsByProblemId(int problemid)
        {
            var result = await problemLogic.GetDetailsByProblemId(problemid);
            return Ok(result);
        }
    }
}

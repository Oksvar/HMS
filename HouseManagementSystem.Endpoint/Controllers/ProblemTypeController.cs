using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.ProblemTypeFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProblemTypeController : Controller
    {
        IProblemTypeLogic ProblemTypeTypeLogic;
        IHubContext<SignalRHub> hubContext;
        public ProblemTypeController(IProblemTypeLogic ProblemTypeTypeLogic, IHubContext<SignalRHub> hubContext)
        {
            this.ProblemTypeTypeLogic = ProblemTypeTypeLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<ProblemType> GetProblemTypes()
        {
            return ProblemTypeTypeLogic.getProblemTypes();
        }

        [HttpGet("{id}")]
        public ProblemType GetById(int id)
        {
            return ProblemTypeTypeLogic.getProblemTypeById(id);
        }
        [HttpPost]
        public void addProblemType([FromBody] ProblemType ProblemType)
        {
            ProblemTypeTypeLogic.addProblemType(ProblemType);
            hubContext.Clients.All.SendAsync("ProblemTypeAdded", ProblemType);
        }
        [HttpDelete("{id}")]
        public void deleteProblemType(int id)
        {
            ProblemTypeTypeLogic.deleteProblemType(id);
            hubContext.Clients.All.SendAsync("ProblemTypeDeleted", id);
        }
        [HttpPut]
        public void updateProblemType([FromBody] ProblemType ProblemType)
        {
            ProblemTypeTypeLogic.updateProblemType(ProblemType.ProblemTypeId, ProblemType.DefaultPriority);
            hubContext.Clients.All.SendAsync("ProblemTypeUpdated");
        }
        [HttpGet("{problemTypeId}/qualification/")]
        public IList<Qualification> GetProblemTypeQualifications(int problemTypeId)
        {
            return ProblemTypeTypeLogic.getQualificationByproblemTypeId(problemTypeId);
        }
    }
}

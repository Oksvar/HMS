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
        [HttpGet("{problemTypeId}/qualifications/")]
        public IList<Qualification> GetProblemTypeQualifications(int problemTypeId)
        {
            return ProblemTypeTypeLogic.getQualificationByproblemTypeId(problemTypeId);
        }
        [HttpGet("{problemTypeId}/problems/")]
        public IList<Problem> GetProblemOfProblemType(int problemTypeId)
        {
            return ProblemTypeTypeLogic.GetProblemsOfproblemType(problemTypeId);
        }
        [HttpGet("{problemTypeId}/requerdInformationType/")]
        public IList<RequiredInformationType> GetActiveProblemsOfProblemType(int problemTypeId)
        {
            return ProblemTypeTypeLogic.RItOfProblemType(problemTypeId);
        }
        [HttpPost("{problemTypeId}/qualifications/{qualificationId}")]
        public void AddQualificationToProblemType(int problemTypeId, int qualificationId)
        {
            ProblemTypeTypeLogic.addQualificationToProblemType(problemTypeId, qualificationId);
            hubContext.Clients.All.SendAsync("QualificationAddedToProblemType");
        }
        [HttpDelete("{problemTypeId}/qulification/{qualificationId}")]
        public void deleteProblemTypeQualification(int problemTypeId, int qualificationId)
        {
            ProblemTypeTypeLogic.deleteQualificationToProblemType(problemTypeId, qualificationId);
            hubContext.Clients.All.SendAsync("QualificationDeletedFromProblemType");
        }
        [HttpPost("{problemTypeId}/requerdInformationType/{requiredInformationTypeId}")]
        public void addProblemTypeRequerdInformationType(int problemTypeId, int requiredInformationTypeId)
        {
            ProblemTypeTypeLogic.addRequerdInformationTypeToProblemType(problemTypeId, requiredInformationTypeId);
            hubContext.Clients.All.SendAsync("RequerdInformationTypeAddedToProblemType");
        }
        [HttpDelete("{problemTypeId}/requerdInformationType/{requiredInformationTypeId}")]
        public void deleteProblemTypeRequerdInformationType(int problemTypeId, int requiredInformationTypeId)
        {
            ProblemTypeTypeLogic.deleteRequerdInformationTypeToProblemType(problemTypeId, requiredInformationTypeId);
            hubContext.Clients.All.SendAsync("RequerdInformationTypeDeletedFromProblemType");
        }
    }
}

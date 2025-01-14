using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.RequiredInformationTypeFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RequiredInformationTypeController : Controller
    {
        IRequiredInformationTypeLogic requiredInformationTypeLogic;
        IHubContext<SignalRHub> hubContext;
        public RequiredInformationTypeController(IRequiredInformationTypeLogic requiredInformationTypeLogic, IHubContext<SignalRHub> hubContext)
        {
            this.requiredInformationTypeLogic = requiredInformationTypeLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<RequiredInformationType> GetRequiredInformationTypes()
        {
            return requiredInformationTypeLogic.getRequiredInformationTypes();
        }

        [HttpGet("{id}")]
        public RequiredInformationType GetById(int id)
        {
            return requiredInformationTypeLogic.getRequiredInformationTypeById(id);
        }
        [HttpPost]
        public void addRequiredInformationType([FromBody] RequiredInformationType requiredInformationType)
        {
            requiredInformationTypeLogic.addRequiredInformationType(requiredInformationType);
            hubContext.Clients.All.SendAsync("RequiredInformationTypeAdded", requiredInformationType);
        }
        [HttpDelete("{id}")]
        public void deleteRequiredInformationType(int id)
        {
            requiredInformationTypeLogic.deleteRequiredInformationType(id);
            hubContext.Clients.All.SendAsync("RequiredInformationTypeDeleted", id);
        }
        [HttpPut]
        public void updateRequiredInformationType([FromBody] RequiredInformationType requiredInformationType)
        {
            requiredInformationTypeLogic.updateRequiredInformationType(requiredInformationType.RequiredInformationTypeId, requiredInformationType.Name, requiredInformationType.Value);
            hubContext.Clients.All.SendAsync("RequiredInformationTypeUpdated");
        }
    }
}

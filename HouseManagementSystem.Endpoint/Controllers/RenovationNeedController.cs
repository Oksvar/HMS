using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.RenovationNeedFolder;
using HouseManagementSystem.Logic.RenovationNeedFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RenovationNeedController
    {
        IRenovationNeedLogic renovationNeedLogic;
        IHubContext<SignalRHub> hubContext;
        public RenovationNeedController(IRenovationNeedLogic renovationNeedLogic, IHubContext<SignalRHub> hubContext)
        {
           this.hubContext = hubContext;
           this.renovationNeedLogic = renovationNeedLogic;
        }
        [HttpGet]
        public IEnumerable<RenovationNeed> GetRenovationNeed()
        {
            return renovationNeedLogic.getRenovationNeeds();
        }

        [HttpGet("{id}")]
        public RenovationNeed GetById(int id)
        {
            return renovationNeedLogic.getRenovationNeedById(id);
        }
        [HttpPost]
        public void addRenovationNeed([FromBody] RenovationNeed RenovationNeed)
        {
            renovationNeedLogic.addRenovationNeed(RenovationNeed);
            hubContext.Clients.All.SendAsync("RenovationNeedAdded", RenovationNeed);
        }
        [HttpDelete("{id}")]
        public void deleteRenovationNeed(int id)
        {
            renovationNeedLogic.deleteRenovationNeed(id);
            hubContext.Clients.All.SendAsync("RenovationNeedDeleted", id);
        }
        [HttpGet("renovationneed/{renovationNeedId}/plans")]
        public IList<RenovationPlan> GetRenovationPlansOfNeed(int renovationNeedId)
        {
            return renovationNeedLogic.GetRenovationPlansOfNeed(renovationNeedId);
        }
        [HttpPut]
        public void updateRenovationNeed([FromBody] RenovationNeed renovationNeed)
        {
            renovationNeedLogic.updateRenovationNeed(renovationNeed.RenovationNeedId,renovationNeed.Name, renovationNeed.Description, renovationNeed.Cost, renovationNeed.Priority, renovationNeed.DeadLine);
            hubContext.Clients.All.SendAsync("RenovationNeedUpdated");
        }
    }
}

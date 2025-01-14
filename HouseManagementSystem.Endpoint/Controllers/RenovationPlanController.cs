using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.RenovationPlanFolder;
using HouseManagementSystem.Logic.RenovationPlanFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RenovationPlanController : Controller
    {
        IRenovationPlanLogic renovationPlanLogic;
        IHubContext<SignalRHub> hubContext;
        public RenovationPlanController(IRenovationPlanLogic renovationPlanLogic, IHubContext<SignalRHub> hubContext)
        {
            this.renovationPlanLogic = renovationPlanLogic;
            this.hubContext = hubContext;
        }

        [HttpGet]
        public IEnumerable<RenovationPlan> GetRenovationPlans()
        {
            return renovationPlanLogic.getRenovationPlans();
        }

        [HttpGet("{id}")]
        public RenovationPlan GetById(int id)
        {
            return renovationPlanLogic.getRenovationPlanById(id);
        }
        [HttpPost]
        public void addRenovationPlan([FromBody] RenovationPlan renovationPlan)
        {
            renovationPlanLogic.addRenovationPlan(renovationPlan);
            hubContext.Clients.All.SendAsync("RenovationPlanAdded", renovationPlan);
        }
        [HttpDelete("{id}")]
        public void deleteRenovationPlan(int id)
        {
            renovationPlanLogic.deleteRenovationPlan(id);
            hubContext.Clients.All.SendAsync("RenovationPlanDeleted", id);
        }
        [HttpPut]
        public void updateRenovationPlan([FromBody] RenovationPlan renovationPlan)
        {
            renovationPlanLogic.updateRenovationPlan(renovationPlan.RenovationPlanId, renovationPlan.Name, renovationPlan.Description);
            hubContext.Clients.All.SendAsync("RenovationPlanUpdated");
        }
    }
}

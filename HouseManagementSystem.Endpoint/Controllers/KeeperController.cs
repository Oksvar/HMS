using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.KeeperFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class KeeperController : Controller
    {
        IKeeperLogic keeperLogic;
        IHubContext<SignalRHub> hubContext;

        public KeeperController(IKeeperLogic keeperLogic, IHubContext<SignalRHub> hubContext)
        {
            this.hubContext = hubContext;
            this.keeperLogic = keeperLogic;
        }
        [HttpGet]
        public IEnumerable<Keeper> GetKeepers() 
        {
            return keeperLogic.getKeepers();
        }
        [HttpGet("{id}")]
        public Keeper getById(int id)
        {
            return keeperLogic.getKeeperById(id);
        }
        [HttpPost]
        public void addKeeper([FromBody] Keeper keeper)
        {
            keeperLogic.addKeeper(keeper);
            hubContext.Clients.All.SendAsync("KeeperAdded", keeper);
        }
        [HttpDelete("{id}")]
        public void deleteKeeper(int id)
        {
            keeperLogic.deleteKeeper(id);
            hubContext.Clients.All.SendAsync("KeeperDeleted", id);
        }
        [HttpPut]
        public void updateKeeper([FromBody] Keeper keeper)
        {
            keeperLogic.updateKeeper(keeper.KeeeperId, keeper.Name, keeper.DateOfBirth, keeper.Email, keeper.Phone, keeper.Comment);
            hubContext.Clients.All.SendAsync("KeeperUpdated");
        }
    }
}

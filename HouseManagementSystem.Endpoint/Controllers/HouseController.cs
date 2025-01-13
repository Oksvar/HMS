using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.HouseFolder;
using HouseManagementSystem.Logic.HouseFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HouseController : Controller
    {
        IHouseLogic houseLogic;
        IHubContext<SignalRHub> hubContext;
        public HouseController(IHouseLogic houseLogic, IHubContext<SignalRHub> hubContext)
        {
            this.houseLogic = houseLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<House> GetHouses()
        {
            return houseLogic.getHouses();
        }

        [HttpGet("{id}")]
        public House GetById(int id)
        {
            return houseLogic.getHouseById(id);
        }
        [HttpPost]
        public void addHouse([FromBody] House House)
        {
            houseLogic.addHouse(House);
            hubContext.Clients.All.SendAsync("HouseAdded", House);
        }
        [HttpDelete("{id}")]
        public void deleteHouse(int id)
        {
            houseLogic.deleteHouse(id);
            hubContext.Clients.All.SendAsync("HouseDeleted", id);
        }
    }
}

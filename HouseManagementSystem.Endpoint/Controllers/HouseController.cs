using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.FlatFolder;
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
        IFlatLogic flatLogic;
        IHubContext<SignalRHub> hubContext;
        public HouseController(IHouseLogic houseLogic, IHubContext<SignalRHub> hubContext, IFlatLogic flatLogic)
        {
            this.flatLogic = flatLogic;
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
        [HttpPut]
        public void updateHouse([FromBody] House House)
        {
            houseLogic.updateHouse(House.HouseId, House.Address,House.HRSZ);
            hubContext.Clients.All.SendAsync("HouseUpdated");
        }
        [HttpGet("{houseId}/flats")]
        public IList<Flat> getFlatInHouseId(int houseId)
        {
            return houseLogic.getFlatsByHouseId(houseId);
        }

    }
}

using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.FloorFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FloorController :Controller
    {
        IFloorLogic floorLogic;
        IHubContext<SignalRHub> hubContext;
        public FloorController(IFloorLogic floorLogic, IHubContext<SignalRHub> hubContext)
        {
            this.floorLogic = floorLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<Floor> GetFloors()
        {
            return floorLogic.getFloors();
        }

        [HttpGet("{id}")]
        public Floor GetById(int id)
        {
            return floorLogic.getFloorById(id);
        }
        [HttpPost]
        public void addFloor([FromBody] Floor Floor)
        {
            floorLogic.addFloor(Floor);
            hubContext.Clients.All.SendAsync("FloorAdded", Floor);
        }
        [HttpDelete("{id}")]
        public void deleteFloor(int id)
        {
            floorLogic.deleteFloor(id);
            hubContext.Clients.All.SendAsync("FloorDeleted", id);
        }
        [HttpGet("floor/{floorId}/flats")]
        public IList<Flat> GetFlatsOfFloor(int floorId)
        {
            return floorLogic.getFlatsOfFloor(floorId);
        }
        [HttpPut]
        public void updateFloor([FromBody] Floor Floor)
        {
            floorLogic.updateFloor(Floor.FloorId,Floor.Staircase, Floor.FloorNumber);
            hubContext.Clients.All.SendAsync("FloorUpdated");
        }
    }
}

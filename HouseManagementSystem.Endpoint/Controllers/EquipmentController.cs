using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.EquipmentFolder;
using HouseManagementSystem.Logic.EquipmentFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class EquipmentController : Controller
    {
        IEquipmentLogic equipmentLogic;
        IHubContext<SignalRHub> hubContext;
        public EquipmentController(IEquipmentLogic equipmentLogic, IHubContext<SignalRHub> hubContext)
        {
            this.hubContext = hubContext;
            this.equipmentLogic = equipmentLogic;
        }
        [HttpGet]
        public IEnumerable<Equipment> GetEquipments()
        {
            return equipmentLogic.getEquipments();
        }

        [HttpGet("{id}")]
        public Equipment GetById(int id)
        {
            return equipmentLogic.getEquipmentById(id);
        }
        [HttpPost]
        public void addEquipment([FromBody] Equipment equipment)
        {
            equipmentLogic.addEquipment(equipment);
            hubContext.Clients.All.SendAsync("EquipmentAdded", equipment);
        }
        [HttpDelete("{id}")]
        public void deleteEquipment(int id)
        {
            equipmentLogic.removeEquipment(id);
            hubContext.Clients.All.SendAsync("EquipmentDeleted", id);
        }
    }
}

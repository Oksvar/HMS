using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.HouseFolder;
using HouseManagementSystem.Logic.MaintananceContactFolder;
using HouseManagementSystem.Logic.MaintenanceWorkFolder;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MaintenanceWorkController : Controller
    {
        IMaintenanceWorkLogic maintenanceWorkLogic;
        IHubContext<SignalRHub> hubContext;
        public MaintenanceWorkController(IMaintenanceWorkLogic maintenanceWorkLogic, IHubContext<SignalRHub> hubContext)
        {
            this.maintenanceWorkLogic = maintenanceWorkLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<MaintenanceWork> GetMaintenanceWorks()
        {
            return maintenanceWorkLogic.getMaintenanceWorks();
        }

        [HttpGet("{id}")]
        public MaintenanceWork GetById(int id)
        {
            return maintenanceWorkLogic.getMaintenanceWorkById(id);
        }
        [HttpPost]
        public void addMaintenanceWork([FromBody] MaintenanceWork maintenanceWork)
        {
            maintenanceWorkLogic.addMaintenanceWork(maintenanceWork);
            hubContext.Clients.All.SendAsync("MaintenanceWorkAdded", maintenanceWork);
        }
        [HttpDelete("{id}")]
        public void deleteMaintenanceWork(int id)
        {
            maintenanceWorkLogic.deleteMaintenanceWork(id);
            hubContext.Clients.All.SendAsync("MaintenanceWorkDeleted", id);
        }
        [HttpPut]
        public void updateMaintenanceWork([FromBody] MaintenanceWork maintenanceWork)
        {
            maintenanceWork.StartDate = null;
            maintenanceWorkLogic.updateMaintenanceWork(maintenanceWork.WorkId, maintenanceWork.StartDate, maintenanceWork.EndDate);
            hubContext.Clients.All.SendAsync("MaintenanceWorkUpdated");
        }
        [HttpGet("{houseId}/MaintenanceWorkInfo")]
        public async Task<IList<MaintenanceWorkDTO>> getMaintenanceWorkDTOByHouseId(int houseId)
        {
            return await maintenanceWorkLogic.GetMaintenanceWorkAsync(houseId);
        }
        [HttpPost("{maintenanceWorkId}/house/{houseId}")]
        public void AddQualificationToMaintenanceContact(int maintenanceWorkId, int houseId)
        {
            maintenanceWorkLogic.assignMaintenanceWorkToHouse(maintenanceWorkId, houseId);
            hubContext.Clients.All.SendAsync("QualificationAddedToMaintenanceContact");
        }
    }
}

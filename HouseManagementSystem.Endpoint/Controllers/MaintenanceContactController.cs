using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.MaintananceContactFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MaintenanceContactController : Controller
    {
        IMaintenanceContactLogic maintenanceContactLogic;
        IHubContext<SignalRHub> hubContext;
        public MaintenanceContactController(IMaintenanceContactLogic maintenanceContactLogic, IHubContext<SignalRHub> hubContext)
        {
            this.maintenanceContactLogic = maintenanceContactLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<MaintenanceContact> GetMaintenanceContacts()
        {
            return maintenanceContactLogic.getMaintananceContacts();
        }

        [HttpGet("{id}")]
        public MaintenanceContact GetById(int id)
        {
            return maintenanceContactLogic.getMaintananceContactById(id);
        }
        [HttpPost]
        public void addMaintenanceContact([FromBody] MaintenanceContact MaintenanceContact)
        {
            maintenanceContactLogic.addMaintananceContact(MaintenanceContact);
            hubContext.Clients.All.SendAsync("MaintenanceContactAdded", MaintenanceContact);
        }
        [HttpDelete("{id}")]
        public void deleteMaintenanceContact(int id)
        {
            maintenanceContactLogic.deleteMaintananceContact(id);
            hubContext.Clients.All.SendAsync("MaintenanceContactDeleted", id);
        }
        [HttpGet("{maintenanceContactId}/qualifications")]
        public IList<Qualification> GetMaintenanceContactQualifications(int maintenanceContactId)
        {
            return maintenanceContactLogic.MaintananceContactQulificcation(maintenanceContactId);
        }

        [HttpPost("{maintenanceContactId}/qualifications/{qualificationId}")]
        public void AddQualificationToMaintenanceContact(int maintenanceContactId, int qualificationId)
        {
            maintenanceContactLogic.assignQualificationToMaintenanceContact(maintenanceContactId, qualificationId);
            hubContext.Clients.All.SendAsync("QualificationAddedToMaintenanceContact");
        }

    }
}

using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.MaintananceContactFolder;
using HouseManagementSystem.Logic.ProblemFolder;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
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
        [HttpPut]
        public void updateMaintenanceContact([FromBody] MaintenanceContact MaintenanceContact)
        {
            maintenanceContactLogic.updateMaintananceContact(MaintenanceContact.ContactId, MaintenanceContact.Name, MaintenanceContact.Phone, MaintenanceContact.Email, MaintenanceContact.Comment);
            hubContext.Clients.All.SendAsync("MaintenanceContactUpdated");
        }

        [HttpDelete("{maintananceContactQualificationId}/qualifications")]
        public void RemoveQualificationFromMaintenanceContact(int maintananceContactQualificationId)
        {
            maintenanceContactLogic.removeQualificationFromMaintenanceContact(maintananceContactQualificationId);
            hubContext.Clients.All.SendAsync("QualificationRemovedFromMaintenanceContact");
        }

        [HttpGet("{maintenanceContactId}/maintananceContactWork")]
        public IList<MaintenanceWork> GetMaintananceContactWork(int maintenanceContactId)
        {
            return maintenanceContactLogic.GetMaintenanceWorks(maintenanceContactId);
        }
        [HttpGet("{problemTypeId}/ContactCard")]
        public async Task<ActionResult<IList<ContactCardDTO>>> GetProblemsByHouseId(int problemTypeId)
        {
            var result = await maintenanceContactLogic.GetMaintenanceCardAsync(problemTypeId);
            return Ok(result);
        }

        [HttpGet("{maintenanceContactId}/ContactCardInfo")]
        public async Task<ActionResult<IList<MaintenanceContactInfoDTO>>> GetMaintenanceContactById(int maintenanceContactId)
        {
            var result = await maintenanceContactLogic.GetMaintenanceInfoAsync(maintenanceContactId);
            return Ok(result);
        }
    }
}

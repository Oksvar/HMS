using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.QualificationFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class QualificationController : Controller
    {
        IQualificationLogic qualificationLogic;
        IHubContext<SignalRHub> hubContext;

        public QualificationController(IQualificationLogic qualificationLogic, IHubContext<SignalRHub> hubContext)
        {
            this.qualificationLogic = qualificationLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<Qualification> GetQualification()
        {
            return qualificationLogic.getQualifications();
        }

        [HttpGet("{id}")]
        public Qualification GetById(int id)
        {
            return qualificationLogic.getQualificationById(id);
        }
        [HttpPost]
        public void addQualification([FromBody] Qualification qualification)
        {
            qualificationLogic.addQualification(qualification);
            hubContext.Clients.All.SendAsync("QualificationAdded", qualification);
        }
        [HttpDelete("{id}")]
        public void deleteQualification(int id)
        {
            qualificationLogic.deleteQualification(id);
            hubContext.Clients.All.SendAsync("QualificationDeleted", id);
        }
        [HttpPut]
        public void updateQualification([FromBody] Qualification qualification)
        {
            qualificationLogic.updateQualification(qualification.QualificationId, qualification.Name, qualification.Description);
            hubContext.Clients.All.SendAsync("QualificationUpdated");
        }
    }
}

using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.RepresentativeFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class RepresentativeController : Controller
    {
        IRepresentativeLogic representativeLogic;
        IHubContext<SignalRHub> hubContext;
        public RepresentativeController(IRepresentativeLogic representativeLogic, IHubContext<SignalRHub> hubContext)
        {
            this.representativeLogic = representativeLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<Representative> GetRepresentatives()
        {
            return representativeLogic.getRepresentatives();
        }

        [HttpGet("{id}")]
        public Representative GetById(int id)
        {
            return representativeLogic.getRepresentativeById(id);
        }
        [HttpPost]
        public void addRepresentative([FromBody] Representative representative)
        {
            representativeLogic.addRepresentative(representative);
            hubContext.Clients.All.SendAsync("RepresentativeAdded", representative);
        }
        [HttpDelete("{id}")]
        public void deleteRepresentative(int id)
        {
            representativeLogic.deleteRepresentative(id);
            hubContext.Clients.All.SendAsync("RepresentativeDeleted", id);
        }
        [HttpPut]
        public void updateRepresentative([FromBody] Representative representative)
        {
            representativeLogic.updateRepresentative(representative.RepresentativeId, representative.Name,representative.DateOfBirth, representative.Phone, representative.Email, representative.Comment);
            hubContext.Clients.All.SendAsync("RepresentativeUpdated");
        }
    }
}

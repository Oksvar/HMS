using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.FlatFolder;
using HouseManagementSystem.Logic.HouseFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FlatController
    {
        IFlatLogic flatLogic;
        IHubContext<SignalRHub> hubContext;
        public FlatController(IFlatLogic flatLogic, IHubContext<SignalRHub> hubContext)
        {
            this.flatLogic = flatLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<Flat> GetFlats()
        {
            return flatLogic.getFlats();
        }

        [HttpGet("{id}")]
        public Flat GetById(int id)
        {
            return flatLogic.getFlatById(id);
        }
        [HttpPost]
        public void addFlat([FromBody] Flat Flat)
        {
            flatLogic.addFlat(Flat);
            hubContext.Clients.All.SendAsync("FlatAdded", Flat);
        }
        [HttpDelete("{id}")]
        public void deleteFlat(int id)
        {
            flatLogic.deleteFlat(id);
            hubContext.Clients.All.SendAsync("FlatDeleted", id);
        }
        [HttpGet("{flatId}/tenants")]
        public IList<Tenant> GetTenantsOfFlat(int flatId)
        {
            return flatLogic.GetTenantsofFlat(flatId);
        }

        [HttpPost("{flatid}/tenant/{tenantid}")]
        public void AddTenantToFlat(int flatid, int tenantid)
        {
            flatLogic.addTenantToFlat(flatid, tenantid);
            hubContext.Clients.All.SendAsync("TenantAddedToFlat");
        }
        [HttpDelete("{flatid}/tenant/{tenantid}")]
        public void removeTenantFromFlat(int flatid, int tenantid)
        {
            flatLogic.removeTenantFromFlat(flatid, tenantid);
            hubContext.Clients.All.SendAsync("TenantRemovedFromFlat");
        }
        [HttpPut]
        public void putFlat([FromBody] Flat Flat)
        {
            flatLogic.updateFlat(Flat.FlatId, Flat.FlatNo, Flat.Size, Flat.CommonCost, Flat.IsWaterMetric, Flat.IsHeatingMetric, Flat.IsGasMetric);
            hubContext.Clients.All.SendAsync("FlatUpdated");
        }
        //[HttpGet("{flatId}/address")]
        //public string GetAddressOfTheFlat(int flatId)
        //{
        //    var address = flatLogic.GetAddressOfTheFlat(flatId);
        //    if (address == "Address not found")
        //    {
        //        throw new KeyNotFoundException("Flat not found or has no assigned house.");
        //    }
        //    return address;
        //}

        [HttpPost("bulkflat")]
        public void addBulkFlats([FromBody] List<Flat> flats)
        {
            foreach (var flat in flats)
            {
                flatLogic.addFlat(flat);
                hubContext.Clients.All.SendAsync("FlatAdded", flat);
            }


        }
    }
}

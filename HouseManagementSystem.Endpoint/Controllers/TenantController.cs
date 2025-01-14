using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.TenantFolder;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TenantController : Controller
    {
        ITenantLogic tenantLogic;
        IHubContext<SignalRHub> hubContext;

        public TenantController(ITenantLogic tenantLogic, IHubContext<SignalRHub> hubContext)
        {
            this.tenantLogic = tenantLogic;
            this.hubContext = hubContext;
        }
        [HttpGet]
        public IEnumerable<Tenant> GetTenants()
        {
            return tenantLogic.getTenants();
        }
        
        [HttpGet("{id}")]
        public Tenant GetById(int id)
        {
            return tenantLogic.getTenantById(id);
        }
        [HttpPost]
        public void addTenant([FromBody] Tenant tenant)
        {
            tenantLogic.addTenant(tenant);
            hubContext.Clients.All.SendAsync("TenantAdded", tenant);
        }
        [HttpDelete("{id}")]
        public void deleteTenant(int id)
        {
            tenantLogic.deleteTenant(id);
            hubContext.Clients.All.SendAsync("TenantDeleted", id);
        }
        [HttpPut]
        public void updateTenant([FromBody] Tenant tenant)
        {
            tenantLogic.updateTenant(tenant.tenantId, tenant.Name, tenant.DateOfBirth, tenant.Phone, tenant.Email, tenant.Comment);
            hubContext.Clients.All.SendAsync("TenantUpdated");
        }
    }
}

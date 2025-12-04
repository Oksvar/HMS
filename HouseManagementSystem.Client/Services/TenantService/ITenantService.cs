using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.TenantService
{
    public interface ITenantService
    {
        List<Tenant> Tenants { get; set; }
        Task GetTenants();
        Task<Tenant> GetOneTenant(int id);
        Task<bool> CreateTenant(Tenant tenant);
        Task UpdateTenant(Tenant tenant);
        Task DeleteTenant(int id);
        Task<bool> BulkTenantsIntoFlats(List<TenantsFlatsDTO> tenants);
    }
}

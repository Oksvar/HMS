using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.TenantService
{
    public class TenantService : ITenantService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public TenantService(IConfiguration configuration, NavigationManager navigationManager, HttpClient httpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            this.httpClient = httpClient;
        }

        public List<Tenant> Tenants { get; set; } = new List<Tenant>();

        public async Task<bool> BulkTenantsIntoFlats(List<TenantsFlatsDTO> tenants)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "tenant/bulk-tenants", tenants);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();

            SetTenant(response);
            return true;
        }

        public async Task<bool> CreateTenant(Tenant tenant)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "tenant", tenant);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }
            response.EnsureSuccessStatusCode();

            SetTenant(response);
            navigationManager.NavigateTo("tenants");

            return true;
        }

        public async Task DeleteTenant(int id)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"tenant/{id}");
            SetTenant(result);
            navigationManager.NavigateTo("tenants");
        }

        public async Task<Tenant> GetOneTenant(int id)
        {
            var result = await httpClient.GetFromJsonAsync<Tenant>(configuration["BaseAddress"] + "tenant/" + id);
            if(result != null)
                return result;
            throw new Exception("The given Tenant does not exist");
        }

        public async Task GetTenants()
        {
            Tenants = new List<Tenant>();
            var result = await httpClient.GetFromJsonAsync<List<Tenant>>(configuration["BaseAddress"] + "tenant");
            if(result != null)
                Tenants = result;
            Tenants = result;
        }

        public async Task UpdateTenant(Tenant tenant)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "tenant", tenant);
            SetTenant(result);
            navigationManager.NavigateTo("tenants");
        }
        private async Task SetTenant(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Tenant>>();
            Tenants = response;
        }
    }
}

using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Client.Pages.House;
using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Net.Http;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.FlatService
{
    public class FlatService : IFlatService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public FlatService(IConfiguration configuration, NavigationManager navigationManager, HttpClient htttpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            httpClient = htttpClient;
        }

        public List<Flat> Flats { get; set; } = new List<Flat>();

        public async Task<bool> CreateFlat(Flat flat)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "flat", flat);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                
                return false;
            }

            response.EnsureSuccessStatusCode();

            SetFlats(response);
            navigationManager.NavigateTo("flats");

            return true;
        }

        public async Task DeleteFlat(int id)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"flat/{id}");
            SetFlats(result);
            navigationManager.NavigateTo("flats");
        }

        public async Task<IList<House>> GetAdressOftheFlat(int id)
        {
            var result = await httpClient.GetFromJsonAsync<List<House>>(configuration["BaseAddress"] + "flat/" + id + "/address");
            if (result != null)
                return result;
            throw new Exception("Error");
        }

        public async Task GetFlats()
        {
            Flats = new List<Flat>();
            var result = await httpClient.GetFromJsonAsync<List<Flat>>(configuration["BaseAddress"] + "flat");
            if (result != null)
                Flats = result;
            Flats = result;
        }

        public async Task<Flat> GetOneFlat(int id)
        {
            var result = await httpClient.GetFromJsonAsync<Flat>(configuration["BaseAddress"] + "flat/" + id);
            if (result != null)
                return result;
            throw new Exception("The given flat does not exist!");
        }

        public async Task UpdateeFlat(Flat flat)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "flat", Flats);
            SetFlats(result);
            navigationManager.NavigateTo("Error");
        }

        private async Task SetFlats(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Flat>>();
            Flats = response;
        }

        public async Task<IList<Tenant>> GetTenantsOfFlat(int id)
        {
            var result = await httpClient.GetFromJsonAsync<List<Tenant>>(configuration["BaseAddress"] + "flat/" + id + "/tenants");
            if (result != null)
                return result;
            throw new Exception("Error");
        }

        public async Task<bool> BulkFlats(List<Flat> flats)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "flat/bulkflat", flats);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }

            response.EnsureSuccessStatusCode();

            SetFlats(response);
            return true;
        }
    }
}

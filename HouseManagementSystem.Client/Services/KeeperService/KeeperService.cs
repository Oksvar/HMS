using HouseManagementSystem.Client.Pages.Keeper;
using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.KeeperService
{
    public class KeeperService : IKeeperService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public KeeperService(IConfiguration configuration, NavigationManager navigationManager, HttpClient httpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            this.httpClient = httpClient;
        }

        public List<Keeper> Keepers { get; set; } = new List<Keeper>();

        public async Task<bool> CreateKeeper(Keeper keeper)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "keeper", keeper);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }
            response.EnsureSuccessStatusCode();

            SetKeepers(response);
            navigationManager.NavigateTo("keepers");

            return true;
        }

        //Testing update after delete
        public async Task DeleteKeeper(int keeperId)
        {
            var response = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"keeper/{keeperId}");

            if (response.IsSuccessStatusCode)
            {
                await GetKeepers(); // Ensure the local list is updated
            }
        }

        public async Task GetKeepers()
        {
            Keepers = new List<Keeper>();
            var result = await httpClient.GetFromJsonAsync<List<Keeper>>(configuration["BaseAddress"] + "keeper");
            if(result != null)
                Keepers = result;
            Keepers = result;
        }

        public async Task<Keeper> GetOnekeeper(int keeperId)
        {
            var result = await httpClient.GetFromJsonAsync<Keeper>(configuration["BaseAddress"] + "keeper/" + keeperId);
            if(result != null)
                return result;
            throw new Exception("The given keeper does not exist");
        }

        public async Task UpdateKeeper(Keeper keeper)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "keeper", keeper);
            SetKeepers(result);
            navigationManager.NavigateTo("keepers");
        }
        private async Task SetKeepers(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Keeper>>();
            Keepers = response;
        }
    }
}

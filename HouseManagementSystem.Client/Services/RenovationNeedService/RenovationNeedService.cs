using HouseManagementSystem.Client.Pages.Equipment;
using HouseManagementSystem.Client.Pages.House;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.RenovationNeedService
{
    public class RenovationNeedService : IRenovationNeedService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public RenovationNeedService(IConfiguration configuration, NavigationManager navigationManager, HttpClient httpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            this.httpClient = httpClient;
        }
        public List<RenovationNeed> Renovations { get; set; } = new List<RenovationNeed>();
        public async Task<bool> CreateRenovation(RenovationNeed renovation)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "renovationneed", renovation);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {

                return false;
            }
            response.EnsureSuccessStatusCode();

            SetRenovationNeed(response);

            return true;
        }

        public async Task<RenovationNeed> GetOneRenovationNeed(int id)
        {
            var result = await httpClient.GetFromJsonAsync<RenovationNeed>(configuration["BaseAddress"] + "renovationneed/" + id);
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<List<RenovationNeed>> getRenovationNeedByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<RenovationNeed>>(configuration["BaseAddress"] + "house/" + houseId + "/renovationNeed");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task UpdateRenovation(RenovationNeed renovation)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "renovationNeed", renovation);
            SetRenovationNeed(result); 
        }

        private async Task SetRenovationNeed(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<RenovationNeed>>();
            Renovations = response;
        }
    }
}

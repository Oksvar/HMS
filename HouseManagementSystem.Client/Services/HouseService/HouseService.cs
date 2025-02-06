using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.HouseService
{
    public class HouseService : IHouseService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;
        public HouseService(HttpClient httpClient, NavigationManager navigationManager, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.navigationManager = navigationManager;
            this.configuration = configuration;
        }
        public List<House> Houses { get; set; } = new List<House>();

        public async Task<bool> CreateHouse(House house)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "house", house);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict) 
            {
                return false;
            }
            response.EnsureSuccessStatusCode();

            SetHouse(response);
            navigationManager.NavigateTo("houses");

            return true;
        }

        public async Task DeleteHouse(int houseId)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"house/{houseId}");
            SetHouse(result);
            navigationManager.NavigateTo("houses");
        }

        public async Task GetHouses()
        {
            Houses = new List<House>();
            var result = await httpClient.GetFromJsonAsync<List<House>>(configuration["BaseAddress"] + "house");
            if(result != null)
            {
                Houses = result;
            Houses = result;
            }
        }

        public async Task<House> GetOneHouse(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<House>(configuration["BaseAddress"] + "house/" + houseId);
            if(result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task UpdateHouse(House house)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "house", house);
            SetHouse(result);
            navigationManager.NavigateTo("houses");
        }
        private async Task SetHouse(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<House>>();
            Houses = response;
        }
        public async Task<IList<Representative>> getRepresentativesByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Representative>>(configuration["BaseAddress"] + "house/" + houseId + "/representative");
            if(result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<IList<Keeper>> getKeeperByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Keeper>>(configuration["BaseAddress"] + "house/" + houseId + "/keeper");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }
    }
}

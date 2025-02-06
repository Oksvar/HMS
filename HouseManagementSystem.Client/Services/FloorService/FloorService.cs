using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.FloorService
{
    public class FloorService : IFloorService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public FloorService(IConfiguration configuration, NavigationManager navigationManager, HttpClient httpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            this.httpClient = httpClient;
        }

        public List<Floor> Floors { get; set; } = new List<Floor>();

        public async Task<bool> CreateFloor(Floor floor)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "floor", floor);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                
                return false;
            }

            response.EnsureSuccessStatusCode(); 

            SetFloors(response);
            navigationManager.NavigateTo("floors");

            return true;
        }

        public async Task DeleteFloor(int floorId)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"floor/{floorId}");
            SetFloors(result);
            navigationManager.NavigateTo("floors");
        }

        public async Task GetFloors()
        {
            Floors = new List<Floor>();
            var result = await httpClient.GetFromJsonAsync<List<Floor>>(configuration["BaseAddress"] + "floor");
            if (result != null)
                Floors = result;
            Floors = result;
        }

        public async Task<Floor> GetOneFloor(int floorId)
        {
            var result = await httpClient.GetFromJsonAsync<Floor>(configuration["BaseAddress"] + "floor/" + floorId);
            if (result != null)
                return result;
            throw new Exception("The given floor does not exist!");
        }

        public async Task UpdateFloor(Floor floor)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "floor", floor);
            SetFloors(result);
            navigationManager.NavigateTo("floors");
        }
        private async Task SetFloors(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Floor>>();
            Floors = response;
        }
    }
}

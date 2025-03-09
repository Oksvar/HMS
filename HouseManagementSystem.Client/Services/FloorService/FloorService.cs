using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net;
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
            navigationManager.NavigateTo("management");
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
            try
            {
                var response = await httpClient.GetAsync(configuration["BaseAddress"] + "floor/" + floorId);

                if (response.IsSuccessStatusCode)
                {
                    if (response.Content.Headers.ContentLength > 0)
                    {
                        return await response.Content.ReadFromJsonAsync<Floor>();
                    }
                    else
                    {
                        Console.WriteLine("Server returned 204 No Content, floor not found");
                        return null;
                    }
                }
                else if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    Console.WriteLine("floor not found (404).");
                    return null;
                }
                else
                {
                    throw new Exception($"Error fetching floor: {response.ReasonPhrase}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error  GetOneFloor: {ex.Message}");
                return null;
            }

        }

        public async Task UpdateFloor(Floor floor)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "floor", floor);
            SetFloors(result);
            navigationManager.NavigateTo("management");
        }
        private async Task SetFloors(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Floor>>();
            Floors = response;
        }
    }
}

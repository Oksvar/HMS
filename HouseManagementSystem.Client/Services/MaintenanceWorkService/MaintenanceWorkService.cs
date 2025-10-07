using HouseManagementSystem.Client.Pages.Equipment;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.MaintenanceWorkService
{
    public class MaintenanceWorkService : IMaintenanceWorkService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;
        public List<MaintenanceWork> MaintenanceWorks { get; set; } = new List<MaintenanceWork>();
        public MaintenanceWorkService(NavigationManager navigationManager, IConfiguration configuration, HttpClient httpClient)
        {
            this.navigationManager = navigationManager;
            this.configuration = configuration;
            _httpClient = httpClient;
        }
        public async Task<List<MaintenanceWorkDTO>> GetMCWorkDTO(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<List<MaintenanceWorkDTO>>(configuration["BaseAddress"] + "MaintenanceWork/" + id + "/MaintenanceWorkInfo");
            if (result != null)
                return result;
            throw new Exception("Error in GetProblemDetailsDTO");  
        }

        public async Task UpdateMaintenanceWork(MaintenanceWork maintenanceWork)
        {
            var result = await _httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "MaintenanceWork", maintenanceWork);
            SetMaintenanceWork(result);
        }

        private async Task SetMaintenanceWork(HttpResponseMessage result)
        {
            var createdWork = await result.Content.ReadFromJsonAsync<MaintenanceWork>();
            if (createdWork != null)
            {
                MaintenanceWorks.Add(createdWork);
            }
        }

        public async Task<MaintenanceWork?> CreateMCWork(MaintenanceWork maintenanceWork)
        {
            var response = await _httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "MaintenanceWork", maintenanceWork);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
                return null;

            response.EnsureSuccessStatusCode();

            var createdWork = await response.Content.ReadFromJsonAsync<MaintenanceWork>();
            return createdWork;
        }


        public async Task<bool> addHouseToWork(int houseId, int maintenanceWorkId)
        {
            var response = await _httpClient.PostAsync($"{configuration["BaseAddress"]}MaintenanceWork/{maintenanceWorkId}/house/{houseId}", null);

            return response.IsSuccessStatusCode;
        }
    }
}

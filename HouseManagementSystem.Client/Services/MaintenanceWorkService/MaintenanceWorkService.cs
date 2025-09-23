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
            var response = await result.Content.ReadFromJsonAsync<List<MaintenanceWork>>();
            MaintenanceWorks = response;
        }
    }
}

using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.EquipmentService
{
    public class EquipmentService : IEquipmentService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public EquipmentService(IConfiguration configuration, NavigationManager navigationManager, HttpClient httpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            this.httpClient = httpClient;
        }

        public List<Equipment> Equipments { get; set; } = new List<Equipment>();

        public async Task<bool> CreateEquipment(Equipment equipment)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "equipment", equipment);
            if(response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
               
                return false;
            }
            response.EnsureSuccessStatusCode();

            SetEquipment(response);
            navigationManager.NavigateTo("equipments");

            return true;
        }

        public async Task DeleteEquipment(int id)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"equipment/{id}");
            SetEquipment(result);
            navigationManager.NavigateTo("equipments");
        }

        public async Task<Equipment> GetOneEquipment(int id)
        {
            var result = await httpClient.GetFromJsonAsync<Equipment>(configuration["BaseAddress"] + "equipment/" + id);
            if (result != null)
                return result;
            throw new Exception("The given representative does not exist!");
        }

        public async Task GetEquipments()
        {
            Equipments = new List<Equipment>();
            var result = await httpClient.GetFromJsonAsync<List<Equipment>>(configuration["BaseAddress"] + "equipment");
            if (result != null)
                Equipments = result;
            Equipments = result;
        }

        public async Task UpdateEquipment(Equipment equipment)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "equipment", equipment);
            SetEquipment(result);
            navigationManager.NavigateTo("equipments");
        }
        private async Task SetEquipment(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Equipment>>();
            Equipments = response;
        }
    }
}

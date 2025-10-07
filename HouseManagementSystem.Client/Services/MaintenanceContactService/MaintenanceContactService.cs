using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.MaintenanceContactService
{
    public class MaintenanceContactService : IMaintenanceContactService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public MaintenanceContactService(IConfiguration configuration, NavigationManager navigationManager, HttpClient httpClient)
        {
            this.configuration = configuration;
            this.navigationManager = navigationManager;
            _httpClient = httpClient;
        }

        public async Task<List<ContactCardDTO>> GetContactCardDTO(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<List<ContactCardDTO>>(configuration["BaseAddress"] + "MaintenanceContact/" + id + "/ContactCard");
            if (result != null)
                return result;
            throw new Exception("Error in GetProblemDetailsDTO");
        }

        public async Task<List<Qualification>> GetContactQualification(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<List<Qualification>>(configuration["BaseAddress"] + "MaintenanceContact/" + id + "/qualifications");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<MaintenanceContactInfoDTO> GetInformationAboutContact(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<MaintenanceContactInfoDTO>(configuration["BaseAddress"] + "MaintenanceContact/" + id + "/ContactCardInfo");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<MaintenanceContact> GetOneContact(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<MaintenanceContact>(configuration["BaseAddress"] + "MaintenanceContact/" + id);
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }
    }
}

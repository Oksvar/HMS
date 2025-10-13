using HouseManagementSystem.Client.Pages.House;
using HouseManagementSystem.Client.Pages.MaintenanceContact;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using System.Drawing;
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

        public List<MaintenanceContact> MaintenanceContacts { get; set; } = new List<MaintenanceContact>();

        public async Task<bool> addQualificationToContact(int contactId, int qualificationId)
        {
            var response = await _httpClient.PostAsync($"{configuration["BaseAddress"]}MaintenanceContact/{contactId}/qualifications/{qualificationId}", null);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CreateContact(MaintenanceContact contact)
        {
            var response = await _httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "MaintenanceContact", contact);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return false;
            }
            response.EnsureSuccessStatusCode();
            SetContact(response);
            return true;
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

        public async Task GetContacts()
        {
            MaintenanceContacts = new List<MaintenanceContact>();
            var result = await _httpClient.GetFromJsonAsync<List<MaintenanceContact>>(configuration["BaseAddress"] + "MaintenanceContact");
            if (result != null)
            {
                MaintenanceContacts = result;
            }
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
        private async Task SetContact(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<MaintenanceContact>>();
            MaintenanceContacts = response;
        }
    }
}

using HouseManagementSystem.Client.Pages.MaintenanceContact;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.Qualifications
{
    public class QualificationService : IQualificationService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;
        public List<Qualification> Qualifications { get; set; } = new List<Qualification>();
        public QualificationService(HttpClient httpClient, NavigationManager navigationManager, IConfiguration configuration)
        {
            _httpClient = httpClient;
            this.navigationManager = navigationManager;
            this.configuration = configuration;
        }
        public async Task<Qualification> GetOneQualification(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<Qualification>(configuration["BaseAddress"] + "Qualification/" + id);
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task GetQualifications()
        {
            Qualifications = new List<Qualification>();
            var result = await _httpClient.GetFromJsonAsync<List<Qualification>>(configuration["BaseAddress"] + "Qualification");
            if (result != null)
            {
                Qualifications = result;
            }
        }
    }
}

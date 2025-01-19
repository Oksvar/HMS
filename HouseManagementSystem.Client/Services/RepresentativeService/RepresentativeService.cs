using HouseManagementSystem.Client.Services.RepresentativeService;
using HouseManagementSystem.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using static System.Net.WebRequestMethods;

namespace HouseManagementSystem.Client.Services.RepresentativeService
{
    public class RepresentativeService : IRepresentativeService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;

        public RepresentativeService(HttpClient httpClient, NavigationManager navigationManager, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.navigationManager = navigationManager;
            this.configuration = configuration;
        }

        public List<Representative> Representatives { get; set; } = new List<Representative>();

        public async Task<bool> CreateRepresentative(Representative representative)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "representative", representative);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                // Handle the case where the representative already exists
                return false;
            }

            response.EnsureSuccessStatusCode(); // Throws an exception if the status code does not indicate success

            SetRepresentatives(response);
            navigationManager.NavigateTo("representatives");

            return true;
        }

        public async Task DeleteRepresentative(int representativeId)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"representative/{representativeId}");
            SetRepresentatives(result);
            navigationManager.NavigateTo("representatives");
        }

        public async Task<Representative> GetOneRepresentative(int representativeId)
        {
            var result = await httpClient.GetFromJsonAsync<Representative>(configuration["BaseAddress"] + "representative/" + representativeId);
            if (result != null)
                return result;
            throw new Exception("The given representative does not exist!");
        }

        public async Task GetRepresentatives()
        {
            Representatives = new List<Representative>();
            var result = await httpClient.GetFromJsonAsync<List<Representative>>(configuration["BaseAddress"] + "representative");
            if (result != null)
                Representatives = result;
            Representatives = result;
        }

        public async Task UpdateRepresentative(Representative representative)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "representative", representative);
            SetRepresentatives(result);
            navigationManager.NavigateTo("representatives");
        }

        private async Task SetRepresentatives(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<Representative>>();
            Representatives = response;
        }
    }
}

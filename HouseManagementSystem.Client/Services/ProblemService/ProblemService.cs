using HouseManagementSystem.Client.Pages.House;
using HouseManagementSystem.Client.Pages.Renovation;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;

namespace HouseManagementSystem.Client.Services.ProblemService
{
    public class ProblemService : IProblemService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;
        public ProblemService(HttpClient httpClient, NavigationManager navigationManager, IConfiguration configuration)
        {
            this._httpClient = httpClient;
            this.navigationManager = navigationManager;
            this.configuration = configuration;
        }

        public List<Problem> Problems { get; set; } = new List<Problem>();

        public async Task<Problem> GetOneProblem(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<Problem>(configuration["BaseAddress"] + "problem/" + id);
            if (result != null)
                return result;
            throw new Exception("Error fetching data");
        }

        public async Task<ProblemDetailsDTO> GetProblemDetailsDTO(int id)
        {
            var result = await _httpClient.GetFromJsonAsync<ProblemDetailsDTO>(configuration["BaseAddress"] + "problem/" + id + "/ProblemDetails");
            if (result != null)
                return result;
            throw new Exception("Error in GetProblemDetailsDTO");
        }

        //private async Task SetProblem(HttpResponseMessage result)
        //{
        //    var response = await result.Content.ReadFromJsonAsync<List<Problem>>();
        //    Problems = response;
        //}
    }
}

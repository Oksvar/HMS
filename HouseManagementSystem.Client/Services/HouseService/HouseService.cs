using HouseManagementSystem.Client.Pages.House;
using HouseManagementSystem.Client.Pages.Keeper;
using HouseManagementSystem.Client.Pages.Representative;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Identity.Client;
using System.Net.Http.Json;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Client.Services.HouseService
{
    public class HouseService : IHouseService
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;
        public HouseService(HttpClient httpClient, NavigationManager navigationManager, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.navigationManager = navigationManager;
            this.configuration = configuration;
        }
        public List<House> Houses { get; set; } = new List<House>();
        public IEnumerable<ResidentsAndStaffDTO> residentsAndStaff { get; set; } = new List<ResidentsAndStaffDTO>();

        public async Task<bool> CreateHouse(HouseCreationDTO houseAndNumOfFloors)
        {
            var response = await httpClient.PostAsJsonAsync(configuration["BaseAddress"] + "house", houseAndNumOfFloors);
            if (response.StatusCode == System.Net.HttpStatusCode.Conflict) 
            {
                return false;
            }
            response.EnsureSuccessStatusCode();

            SetHouse(response);
            navigationManager.NavigateTo("houses");

            return true;
        }

        public async Task DeleteHouse(int houseId)
        {
            var result = await httpClient.DeleteAsync(configuration["BaseAddress"] + $"house/{houseId}");
            SetHouse(result);
            navigationManager.NavigateTo("houses");
        }

        public async Task GetHouses()
        {
            Houses = new List<House>();
            var result = await httpClient.GetFromJsonAsync<List<House>>(configuration["BaseAddress"] + "house");
            if(result != null)
            {
                Houses = result;
            }
        }

        public async Task<House> GetOneHouse(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<House>(configuration["BaseAddress"] + "house/" + houseId);
            if(result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task UpdateHouse(House house)
        {
            var result = await httpClient.PutAsJsonAsync(configuration["BaseAddress"] + "house", house);
            SetHouse(result);
            navigationManager.NavigateTo("houses");
        }
        private async Task SetHouse(HttpResponseMessage result)
        {
            var response = await result.Content.ReadFromJsonAsync<List<House>>();
            Houses = response;
        }
        public async Task<List<Representative>> getRepresentativesByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Representative>>(configuration["BaseAddress"] + "house/" + houseId + "/representative");
            if(result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<List<Keeper>> getKeeperByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Keeper>>(configuration["BaseAddress"] + "house/" + houseId + "/keeper");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<List<Floor>> getFloorsByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Floor>>(configuration["BaseAddress"] + "house/" + houseId + "/floors");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<List<Equipment>> getEquipmentByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Equipment>>(configuration["BaseAddress"] + "house/" + houseId + "/equipments");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<bool> addRepresentativeToHouse(int houseId, int representativeId)
        {
            var response = await httpClient.PostAsync($"{configuration["BaseAddress"]}house/{houseId}/representative/{representativeId}",null);

            return response.IsSuccessStatusCode;
        }
        public async Task<bool> addKeeperToHouse(int houseId, int keeperId)
        {
            var response = await httpClient.PostAsync($"{configuration["BaseAddress"]}house/{houseId}/keeper/{keeperId}", null);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRepHouseConnection(int houseId, int representativeId)
        {
            var response = await httpClient.DeleteAsync($"{configuration["BaseAddress"]}house/{houseId}/representative/{representativeId}");

            if (response.IsSuccessStatusCode)
            {
                SetHouse(response); 
                return true;
            }
            return false;

        }

        public async Task<bool> DeleteKeeperHouseConnection(int houseId, int keeperId)
        {
            var response = await httpClient.DeleteAsync($"{configuration["BaseAddress"]}house/{houseId}/keeper/{keeperId}");

            if (response.IsSuccessStatusCode)
            {
                SetHouse(response);
                return true;
            }

            return false;

        }
        public async Task<List<Flat>> getFlatsByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<Flat>>(configuration["BaseAddress"] + "house/" + houseId + "/flats");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task<List<ActiveProblemsDTO>> getProblemsByHouseId(int houseId)
        {
            var result = await httpClient.GetFromJsonAsync<List<ActiveProblemsDTO>>(configuration["BaseAddress"] + "problem/" + houseId + "/ActiveHouseProblems");
            if (result != null)
                return result;
            throw new Exception("This given house does not exist");
        }

        public async Task GetResidentsAndStaff()
        {
            residentsAndStaff = new List<ResidentsAndStaffDTO>();
            var result = await httpClient.GetFromJsonAsync<List<ResidentsAndStaffDTO>>(configuration["BaseAddress"] + "ResidentsAndStaffDTO");
            if (result != null)
            {
                residentsAndStaff = result;
            }
        }

        public async Task<ResidentsAndStaffDTO> GetResidentsAndStaffById(int residentId, RoleType roleType)
        {
            var url = configuration["BaseAddress"] + "house/SingleResident/" + residentId + "/" + roleType;
            var result = await httpClient.GetFromJsonAsync<ResidentsAndStaffDTO>(url);
            if (result != null)
                return result;
            throw new Exception("Error at GetResidentsAndStaffById");
        }
    }
}

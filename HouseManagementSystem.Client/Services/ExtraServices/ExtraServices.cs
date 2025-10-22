using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components;
using System.Net.Http;
using System.Net.Http.Json;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Client.Services.ExtraServices
{
    public class ExtraServices
    {
        private readonly HttpClient httpClient;
        private readonly NavigationManager navigationManager;
        private readonly IConfiguration configuration;
        public ExtraServices(HttpClient httpClient, NavigationManager navigationManager, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            this.navigationManager = navigationManager;
            this.configuration = configuration;
        }
        public async Task UpdateResident(ResidentsAndStaffDTO resident)
        {
            //Console.WriteLine($"Sending resident DTO: Id={resident.Id}, Role={resident.RoleType}");
            string endpoint = resident.RoleType switch
            {
                RoleType.Tenant => "tenant",
                RoleType.Keeper => "keeper",
                RoleType.Representative => "representative",
                _ => throw new ArgumentOutOfRangeException(nameof(resident.RoleType))
            };

            var url = $"{configuration["BaseAddress"]}{endpoint}";

            object entityToSend = resident.RoleType switch
            {
                RoleType.Tenant => new Tenant
                {
                    tenantId = resident.Id,
                    Name = resident.Name,
                    DateOfBirth = resident.DateOfBirth,
                    Phone = resident.Phone,
                    Email = resident.Email,
                    Comment = resident.Comment
                },
                RoleType.Keeper => new Keeper
                {
                    KeeeperId = resident.Id,
                    Name = resident.Name,
                    DateOfBirth = resident.DateOfBirth,
                    Phone = resident.Phone,
                    Email = resident.Email,
                    Comment = resident.Comment
                },
                RoleType.Representative => new Representative
                {
                    RepresentativeId = resident.Id,
                    Name = resident.Name,
                    DateOfBirth = resident.DateOfBirth,
                    Phone = resident.Phone,
                    Email = resident.Email,
                    Comment = resident.Comment
                },
                _ => throw new ArgumentOutOfRangeException()
            };

            var response = await httpClient.PutAsJsonAsync(url, entityToSend);
            response.EnsureSuccessStatusCode();
        }
    }
}

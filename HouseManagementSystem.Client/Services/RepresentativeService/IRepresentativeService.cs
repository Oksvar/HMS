using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.RepresentativeService
{
    public interface IRepresentativeService
    {
        List<Representative> Representatives { get; set; }
        Task GetRepresentatives();
        Task<Representative> GetOneRepresentative(int representativeId);
        Task<bool> CreateRepresentative(Representative representative);
        Task UpdateRepresentative(Representative representative);
        Task DeleteRepresentative(int representativeId);
    }
}

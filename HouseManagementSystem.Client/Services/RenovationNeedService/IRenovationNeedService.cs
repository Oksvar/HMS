using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.RenovationNeedService
{
    public interface IRenovationNeedService
    {
        Task<RenovationNeed> GetOneRenovationNeed(int id);
        Task<List<RenovationNeed>> getRenovationNeedByHouseId(int houseId);
        Task<bool> CreateRenovation(RenovationNeed renovation);
        Task UpdateRenovation (RenovationNeed renovation);
    }
}

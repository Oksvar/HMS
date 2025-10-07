using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using System.Net.Http;

namespace HouseManagementSystem.Client.Services.MaintenanceWorkService
{
    public interface IMaintenanceWorkService
    {
        Task<List<MaintenanceWorkDTO>> GetMCWorkDTO(int id);
        Task UpdateMaintenanceWork(MaintenanceWork maintenanceWork);
        Task<MaintenanceWork?> CreateMCWork(MaintenanceWork maintenanceWork);
        Task<bool> addHouseToWork(int houseId, int maintenanceWorkId);
        
    }
}

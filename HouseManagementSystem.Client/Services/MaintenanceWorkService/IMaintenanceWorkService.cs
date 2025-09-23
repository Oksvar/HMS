using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.MaintenanceWorkService
{
    public interface IMaintenanceWorkService
    {
        Task<List<MaintenanceWorkDTO>> GetMCWorkDTO(int id);
        Task UpdateMaintenanceWork(MaintenanceWork maintenanceWork);
    }
}

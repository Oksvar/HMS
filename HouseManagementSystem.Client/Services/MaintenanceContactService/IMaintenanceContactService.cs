using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.MaintenanceContactService
{
    public interface IMaintenanceContactService
    {
        Task<List<ContactCardDTO>> GetContactCardDTO(int id);
    }
}

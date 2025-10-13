using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.MaintenanceContactService
{
    public interface IMaintenanceContactService
    {
        Task<bool> CreateContact(MaintenanceContact contact);
        List<MaintenanceContact> MaintenanceContacts { get; set; }
        Task<List<ContactCardDTO>> GetContactCardDTO(int id);
        Task<MaintenanceContact> GetOneContact(int id);
        Task<List<Qualification>> GetContactQualification(int id);
        Task<MaintenanceContactInfoDTO> GetInformationAboutContact(int id);
        Task GetContacts();
        Task<bool> addQualificationToContact(int qualificationId, int contactId);
    }
}

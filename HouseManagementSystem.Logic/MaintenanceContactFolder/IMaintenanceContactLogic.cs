using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.MaintananceContactFolder
{
    public interface IMaintenanceContactLogic
    {
        void addMaintananceContact(MaintenanceContact maintananceContact);

        void deleteMaintananceContact(int id);
        void updateMaintananceContact(int id, string name, string phone, string email, string comment);
        MaintenanceContact getMaintananceContactById(int id);
        IList<MaintenanceContact> getMaintananceContacts();
        IList<Qualification> MaintananceContactQulificcation(int MCid);
        void assignQualificationToMaintenanceContact(int MCid, int Qid);
        void removeQualificationFromMaintenanceContact(int MCQid);
        IList<MaintenanceWork> GetMaintenanceWorks(int MCid);
        Task<IList<ContactCardDTO>> GetMaintenanceCardAsync(int problemTypeId);
        Task<MaintenanceContactInfoDTO> GetMaintenanceInfoAsync(int id);
    }
}

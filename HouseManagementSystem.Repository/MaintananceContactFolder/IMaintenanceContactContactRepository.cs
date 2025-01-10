using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.MaintananceContactFolder
{
    public interface IMaintenanceContactContactRepository : IRepository<MaintenanceContact>
    {
        void addMaintananceContact(MaintenanceContact maintananceContact);
        void deleteMaintananceContact(int id);
        void updateMaintananceContact(int id, string name, string phone, string email, string comment);
    }
}
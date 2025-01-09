using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.MaintananceContactFolder
{
    public interface IMaintanananceContactRepository : IRepository<MaintenanceContact>
    {
        void addMaintananceCOntact(MaintenanceContact maintananceContact);
        void deleteMaintananceCOntact(int id);
        void updateMaintananceCOntact(int id, string name, string phone, string email, string comment);
    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.MaintenanceContactQualificationFolder
{
    public interface IMaintenanceContactQualificationRepository : IRepository<MaintenanceContactQualification>
    {
        void addMaintenanceContactQualification(MaintenanceContactQualification maintenanceContactQualification);
        void deleteMaintenanceContactQualification(int id);

        IMaintenanceContactContactRepository MaintanananceContact { get; }
        IQualificationRepository Qualification { get; }

        void save();
    }
}

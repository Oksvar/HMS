using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.MaintenanceWorkFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.MaintananceWorkHouseFolder
{
    public interface IMaintananceWorkHouseRepository : IRepository<MaintenanceWorkHouse>
    {
        void addMaintenanceWorkHouse(MaintenanceWorkHouse maintenanceWorkHouse);
        void deleteMaintenanceWorkHouse(int id);

        IMaintenanceWorkRepository maintenanceWork { get; }
        IHouseRepository House { get; }

        void save();
    }
}

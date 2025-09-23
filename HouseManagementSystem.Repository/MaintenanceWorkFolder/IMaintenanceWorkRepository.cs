using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Repository.MaintenanceWorkFolder
{
    public interface IMaintenanceWorkRepository : IRepository<MaintenanceWork>
    {
        void addMaintenanceWork(MaintenanceWork maintenanceWork);
        void deleteMaintenanceWork(int id);
        void updateMaintenanceWork(int id, WorkStatus status);
    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Logic.MaintenanceWorkFolder
{
    public interface IMaintenanceWorkLogic
    {
        void addMaintenanceWork(MaintenanceWork maintenanceWork);

        void deleteMaintenanceWork(int id);
        void updateMaintenanceWork(int id, WorkStatus status);
        MaintenanceWork getMaintenanceWorkById(int id);
        IList<MaintenanceWork> getMaintenanceWorks();
        Task<IList<MaintenanceWorkDTO>> GetMaintenanceWorkAsync(int houseId);
        void assignMaintenanceWorkToHouse(int MCid, int houseId);
    }
}

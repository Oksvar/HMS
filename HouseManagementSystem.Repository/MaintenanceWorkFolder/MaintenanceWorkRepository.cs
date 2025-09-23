using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Repository.MaintenanceWorkFolder
{
    public class MaintenanceWorkRepository : Repository<MaintenanceWork>, IMaintenanceWorkRepository
    {
        public MaintenanceWorkRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addMaintenanceWork(MaintenanceWork maintenanceWork)
        {
            dBContextManagement.MaintenanceWorks.Add(maintenanceWork);
            dBContextManagement.SaveChanges();
        }

        public void deleteMaintenanceWork(int id)
        {
            dBContextManagement.MaintenanceWorks.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override MaintenanceWork GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.WorkId == id);
        }

        public void updateMaintenanceWork(int id, WorkStatus status)
        {
            var maintenanceWork = GetOne(id);
            //maintenanceWork.StartDate = start;
            //maintenanceWork.EndDate = end;
            maintenanceWork.Status = status;
            dBContextManagement.SaveChanges();
        }
    }
}

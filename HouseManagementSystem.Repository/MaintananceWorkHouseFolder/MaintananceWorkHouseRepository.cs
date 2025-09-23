using HouseManagementSystem.Data;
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
    public class MaintananceWorkHouseRepository : Repository<MaintenanceWorkHouse>, IMaintananceWorkHouseRepository
    {
        private MaintenanceWorkRepository MaintenanceWorkRepo;
        private HouseRepository HouseRepo;
        public MaintananceWorkHouseRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IMaintenanceWorkRepository maintenanceWork { get { return MaintenanceWorkRepo = MaintenanceWorkRepo ?? new MaintenanceWorkRepository(dBContextManagement); } }

        public IHouseRepository House { get { return HouseRepo = HouseRepo ?? new HouseRepository(dBContextManagement); } }

        public void addMaintenanceWorkHouse(MaintenanceWorkHouse maintenanceWorkHouse)
        {
            dBContextManagement.MaintenanceWorkHouses.Add(maintenanceWorkHouse);
            dBContextManagement.SaveChanges();
        }

        public void deleteMaintenanceWorkHouse(int id)
        {
            dBContextManagement.MaintenanceWorkHouses.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override MaintenanceWorkHouse GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.MaintananceWorkHouseId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

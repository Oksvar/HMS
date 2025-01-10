using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.MaintenanceContactQualificationFolder
{
    public class MaintenanceContactQualificationRepository : Repository<MaintenanceContactQualification>, IMaintenanceContactQualificationRepository
    {
        private MaintenanceContactRepository MaintenanceContactRepo;
        private  QualificationRepository QualificationRepo;
        public MaintenanceContactQualificationRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IMaintenanceContactContactRepository MaintanananceContact { get { return MaintenanceContactRepo = MaintenanceContactRepo ?? new MaintenanceContactRepository(dBContextManagement); } }

        public IQualificationRepository Qualification { get { return QualificationRepo = QualificationRepo ?? new QualificationRepository(dBContextManagement); } }

        public void addMaintenanceContactQualification(MaintenanceContactQualification maintenanceContactQualification)
        {
            dBContextManagement.MaintenanceContactQualifications.Add(maintenanceContactQualification);
            dBContextManagement.SaveChanges();
        }

        public void deleteMaintenanceContactQualification(int id)
        {
            dBContextManagement.MaintenanceContactQualifications.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override MaintenanceContactQualification GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.MaintananceContactQualificationId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

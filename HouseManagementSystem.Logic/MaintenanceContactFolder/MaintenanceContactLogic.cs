using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.MaintenanceContactQualificationFolder;
using HouseManagementSystem.Repository.MaintenanceWorkFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.MaintananceContactFolder
{
    public class MaintenanceContactLogic : IMaintenanceContactLogic
    {
        IMaintenanceContactContactRepository repository;
        IQualificationRepository qualificationRepository;
        IMaintenanceContactQualificationRepository maintenancecontactQualification;
        IMaintenanceWorkRepository maintenanceworkRepository;
        public MaintenanceContactLogic(IMaintenanceContactContactRepository repository, IQualificationRepository qualificationRepository, IMaintenanceContactQualificationRepository MaintenanceContactQualification, IMaintenanceWorkRepository maintenanceworkRepository)
        {
            this.repository = repository;
            this.qualificationRepository = qualificationRepository;
            this.maintenancecontactQualification = MaintenanceContactQualification;
            this.maintenanceworkRepository = maintenanceworkRepository;
        }

        public void addMaintananceContact(MaintenanceContact maintananceContact)
        {
            repository.addMaintananceContact(maintananceContact);
        }

        public void assignQualificationToMaintenanceContact(int MCid, int Qid)
        {
            MaintenanceContactQualification maintenanceContactQualification = new MaintenanceContactQualification() { MaintenanceContactId = MCid, QualificationId = Qid };
            maintenancecontactQualification.addMaintenanceContactQualification(maintenanceContactQualification);
        }

        public void deleteMaintananceContact(int id)
        {
            repository.deleteMaintananceContact(id);
        }

        public MaintenanceContact getMaintananceContactById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<MaintenanceContact> getMaintananceContacts()
        {
            return repository.GetAll().ToList();
        }

        public IList<MaintenanceWork> GetMaintenanceWorks(int MCid)
        {
            return maintenanceworkRepository.GetAll().Where(x => x.MaintenanceContactId == MCid).ToList();
        }

        public IList<Qualification> MaintananceContactQulificcation(int MCid)
        {
            return maintenancecontactQualification.GetAll().Where(x => x.MaintenanceContactId == MCid).Select(ql => ql.Qualification).ToList();
        }

        public void removeQualificationFromMaintenanceContact(int MCQid)
        {
            maintenancecontactQualification.deleteMaintenanceContactQualification(MCQid);
        }

        public void updateMaintananceContact(int id, string name, string phone, string email, string comment)
        {
            repository.updateMaintananceContact(id, name, phone, email, comment);
        }
    }
}

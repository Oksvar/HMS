using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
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
        public MaintenanceContactLogic(IMaintenanceContactContactRepository repository)
        {
            this.repository = repository;
        }

        public void addMaintananceContact(MaintenanceContact maintananceContact)
        {
            repository.addMaintananceContact(maintananceContact);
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

        public void updateMaintananceContact(int id, string name, string phone, string email, string comment)
        {
            repository.updateMaintananceContact(id, name, phone, email, comment);
        }
    }
}

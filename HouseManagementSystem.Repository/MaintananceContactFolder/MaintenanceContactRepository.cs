using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.MaintananceContactFolder
{
    public class MaintenanceContactRepository : Repository<MaintenanceContact>, IMaintenanceContactContactRepository
    {
        public MaintenanceContactRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addMaintananceContact(MaintenanceContact maintananceContact)
        {
            dBContextManagement.MaintenanceContacts.Add(maintananceContact);
            dBContextManagement.SaveChanges();
        }

        public void deleteMaintananceContact(int id)
        {
            dBContextManagement.MaintenanceContacts.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override MaintenanceContact GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.ContactId == id);
        }

        public void updateMaintananceContact(int id, string name, string phone, string email, string comment)
        {
            var maintananceContact = GetOne(id);
            maintananceContact.Name = name;
            maintananceContact.Phone = phone;
            maintananceContact.Email = email;
            maintananceContact.Comment = comment;
            dBContextManagement.SaveChanges();
        }
    }
}

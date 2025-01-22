using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.TenantFolder
{
    public class TenantLogic : ITenantLogic
    {
        ITenantRepository repository;
        public TenantLogic(ITenantRepository repository)
        {
            this.repository = repository;
        }
        public void addTenant(Tenant tenant)
        {
            repository.addTenant(tenant);
        }

        public void deleteTenant(int id)
        {
            repository.removeTenant(id);
        }

        public Tenant getTenantById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Tenant> getTenants()
        {
            return repository.GetAll().ToList();
        }

        public void updateTenant(int id, string name, DateTime dateofbirth, string phone, string email, string Comment)
        {
            repository.updateTenant(id, name, dateofbirth, phone, email, Comment);
        }
    }
}

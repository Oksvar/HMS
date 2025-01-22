using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.TenantFolder
{
    public interface ITenantLogic
    {
        void addTenant(Tenant tenant);
        void deleteTenant(int id);
        void updateTenant(int id, string name, DateTime dateofbirth, string phone, string email, string Comment);
        Tenant getTenantById(int id);
        IList<Tenant> getTenants();
    }
}

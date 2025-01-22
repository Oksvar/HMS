using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.TenantFolder
{
    public interface ITenantRepository : IRepository<Tenant>
    {
        void addTenant(Tenant tenant);
        void removeTenant(int id);
        void updateTenant(int id, string name, DateTime dateofbirth, string phone, string email, string Comment);
    }
}

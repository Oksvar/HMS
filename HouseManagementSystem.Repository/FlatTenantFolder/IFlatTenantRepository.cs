using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.FlatTenantFolder
{
    public interface IFlatTenantRepository : IRepository<FlatTenant>
    {
        void addFlatTenant(FlatTenant flatTenant);
        void deleteFlatTenant(int id);

        IFlatRepository Flat { get; }
        ITenantRepository Tenant { get; }

        void save();
    }
}

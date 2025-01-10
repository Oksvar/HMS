using HouseManagementSystem.Data;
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
    public class FlatTenantRepository : Repository<FlatTenant>, IFlatTenantRepository
    {
        private FlatRepository _flatRepository;
        private TenantRepository _tenantRepository;
        public FlatTenantRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IFlatRepository Flat { get { return _flatRepository = _flatRepository ?? new FlatRepository(dBContextManagement); } }

        public ITenantRepository Tenant { get { return _tenantRepository = _tenantRepository ?? new TenantRepository(dBContextManagement); } }


        public void addFlatTenant(FlatTenant flatTenant)
        {
            dBContextManagement.FlatTenants.Add(flatTenant);
            dBContextManagement.SaveChanges();
        }

        public void deleteFlatTenant(int id)
        {
            dBContextManagement.FlatTenants.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override FlatTenant GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.FlatTenantId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

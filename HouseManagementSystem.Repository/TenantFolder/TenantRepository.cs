using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.TenantFolder
{
    public class TenantRepository : Repository<Tenant>, ITenantRepository
    {
        public TenantRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {            
        }

        public void addTenant(Tenant tenant)
        {
            dBContextManagement.Tenants.Add(tenant);
            dBContextManagement.SaveChanges();
        }

        public override Tenant GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.tenantId == id);
        }

        public void removeTenant(int id)
        {
            dBContextManagement.Tenants.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public void updateTenant(int id, string name, DateTime dateofbirth, string phone, string email, string Comment)
        {
            var tenant = GetOne(id);
            tenant.Name = name;
            tenant.DateOfBirth = dateofbirth;
            tenant.Phone = phone;
            tenant.Email = email;
            tenant.Comment = Comment;
            dBContextManagement.SaveChanges();
        }
    }
}

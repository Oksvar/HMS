using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatTenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RequiredInformationTypeFolder
{
    public class RequiredInformationTypeRepository : Repository<RequiredInformationType>, IRequiredInformationTypeRepository
    {
        public RequiredInformationTypeRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addRequiredInformationType(RequiredInformationType requiredInformationType)
        {
            dBContextManagement.RequiredInformationTypes.Add(requiredInformationType);
            dBContextManagement.SaveChanges();
        }

        public void deleteRequiredInformationType(int id)
        {
            dBContextManagement.RequiredInformationTypes.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override RequiredInformationType GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.RequiredInformationTypeId == id);
        }

        public void updateRequiredInformationType(int id, string name, string value)
        {
           var requiredInformationType = GetOne(id);
            requiredInformationType.Name = name;
            requiredInformationType.Value = value;
            dBContextManagement.SaveChanges();
        }
    }
}

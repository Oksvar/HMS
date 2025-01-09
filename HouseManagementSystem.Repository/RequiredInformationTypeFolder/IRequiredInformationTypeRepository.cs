using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.RequiredInformationTypeFolder
{
    public interface IRequiredInformationTypeRepository : IRepository<RequiredInformationType>
    {
        void addRequiredInformationType(RequiredInformationType requiredInformationType);
        void deleteRequiredInformationType(int id);
        void updateRequiredInformationType(int id, string name, string value);
    }
}

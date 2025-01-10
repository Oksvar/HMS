using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.RequiredInformationTypeFolder
{
    public interface IRequiredInformationTypeLogic
    {
        void addRequiredInformationType(RequiredInformationType requiredInformationType);
        void deleteRequiredInformationType(int id);
        void updateRequiredInformationType(int id, string name, string value);
        RequiredInformationType getRequiredInformationTypeById(int id);
        IList<RequiredInformationType> getRequiredInformationTypes();
    }
}

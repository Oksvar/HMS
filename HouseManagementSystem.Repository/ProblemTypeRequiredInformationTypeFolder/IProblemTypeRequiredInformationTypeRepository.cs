using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.RequiredInformationTypeFolder;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemTypeRequiredInformationTypeFolder
{
    public interface IProblemTypeRequiredInformationTypeRepository : IRepository<ProblemTypeRequiredInformationType>
    {
        void addProblemTypeRequiredInformationType(ProblemTypeRequiredInformationType problemTypeRequiredInformationType);
        void deleteProblemTypeRequiredInformationType(int id);

        IProblemTypeRepository ProblemType { get; }
        IRequiredInformationTypeRepository RequiredInformationType { get; }

        void save();
    }
}

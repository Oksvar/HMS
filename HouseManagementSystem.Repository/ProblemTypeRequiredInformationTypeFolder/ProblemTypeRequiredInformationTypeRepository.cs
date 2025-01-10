using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FlatTenantFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.RequiredInformationTypeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemTypeRequiredInformationTypeFolder
{
    public class ProblemTypeRequiredInformationTypeRepository : Repository<ProblemTypeRequiredInformationType>, IProblemTypeRequiredInformationTypeRepository
    {
        private ProblemTypeRepository problemTypeRepository;
        private RequiredInformationTypeRepository requiredInformationTypeRepository;
        public ProblemTypeRequiredInformationTypeRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IProblemTypeRepository ProblemType { get { return problemTypeRepository = problemTypeRepository ?? new ProblemTypeRepository(dBContextManagement); } }

        public IRequiredInformationTypeRepository RequiredInformationType { get { return requiredInformationTypeRepository = requiredInformationTypeRepository ?? new RequiredInformationTypeRepository(dBContextManagement); } }

        public void addProblemTypeRequiredInformationType(ProblemTypeRequiredInformationType problemTypeRequiredInformationType)
        {
            dBContextManagement.ProblemTypeRequiredInformationTypes.Add(problemTypeRequiredInformationType);
            dBContextManagement.SaveChanges();
        }

        public void deleteProblemTypeRequiredInformationType(int id)
        {
            dBContextManagement.ProblemTypeRequiredInformationTypes.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override ProblemTypeRequiredInformationType GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.ProblemTypeRequiredInformationTypeId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

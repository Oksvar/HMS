using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FlatTenantFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemTypeQualificationFolder
{
    public class ProblemTypeQualificationRepository : Repository<ProblemTypeQualification>, IProblemTypeQualificationRepository
    {
        private QualificationRepository _qualificationRepository;
        private ProblemTypeRepository _problemTypeRepository;
        public ProblemTypeQualificationRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IProblemTypeRepository ProblemType { get { return _problemTypeRepository = _problemTypeRepository ?? new ProblemTypeRepository(dBContextManagement); } }

        public IQualificationRepository Qualification { get { return _qualificationRepository = _qualificationRepository ?? new QualificationRepository(dBContextManagement); } }

        public void addProblemTypeQualification(ProblemTypeQualification problemTypeQualification)
        {
            dBContextManagement.ProblemTypeQualifications.Add(problemTypeQualification);
            dBContextManagement.SaveChanges();
        }

        public void deleteProblemTypeQualification(int id)
        {
            dBContextManagement.ProblemTypeQualifications.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override ProblemTypeQualification GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.ProblemTypeQualificationId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

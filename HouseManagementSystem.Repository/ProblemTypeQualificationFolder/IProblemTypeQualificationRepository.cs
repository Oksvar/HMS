using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.QualificationFolder;
using HouseManagementSystem.Repository.TenantFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemTypeQualificationFolder
{
    public interface IProblemTypeQualificationRepository : IRepository<ProblemTypeQualification>
    {
        void addProblemTypeQualification(ProblemTypeQualification problemTypeQualification);
        void deleteProblemTypeQualification(int id);

        IProblemTypeRepository ProblemType { get; }
        IQualificationRepository Qualification { get; }

        void save();
    }
}

using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemTypeFolder
{
    public class ProblemTypeRepository : Repository<ProblemType>, IProblemTypeRepository
    {
        public ProblemTypeRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addProblemType(ProblemType problemType)
        {
            dBContextManagement.ProblemTypes.Add(problemType);
            dBContextManagement.SaveChanges();
        }

        public void deleteProblemType(int id)
        {
            dBContextManagement.ProblemTypes.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override ProblemType GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.ProblemTypeId == id);
        }

        public void updateProblemType(int id, int defaultPriority)
        {
            var problemType = GetOne(id);
            problemType.DefaultPriority = defaultPriority;
            dBContextManagement.SaveChanges();
        }
    }
}

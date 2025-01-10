using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.ProblemFolder
{
    public class ProblemRepository : Repository<Problem>, IProblemRepository
    {
        public ProblemRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addProblem(Problem problem)
        {
            dBContextManagement.Problems.Add(problem);
            dBContextManagement.SaveChanges();
        }

        public void deleteProblem(int id)
        {
            dBContextManagement.Problems.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override Problem GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.ProblemId == id);
        }

        public void updateProblem(int id, int priority, string title, string description)
        {
            var problem = GetOne(id);
            problem.Priority = priority;
            problem.Title = title;
            problem.Description = description;
            dBContextManagement.SaveChanges();
        }
    }
}

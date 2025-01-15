using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.ProblemTypeQualificationFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.ProblemTypeFolder
{
    public class ProblemTypeLogic : IProblemTypeLogic
    {
        IProblemTypeRepository repository;
        IProblemTypeQualificationRepository problemTypeQualificationRepository;
        public ProblemTypeLogic(IProblemTypeRepository repository, 
            IProblemTypeQualificationRepository problemTypeQualificationRepository)
        {
              this.repository = repository;
            this.problemTypeQualificationRepository = problemTypeQualificationRepository;
        }
        public void addProblemType(ProblemType problemType)
        {
            repository.addProblemType(problemType);
        }

        public void deleteProblemType(int id)
        {
           repository.deleteProblemType(id);
        }

        public ProblemType getProblemTypeById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<ProblemType> getProblemTypes()
        {
            return repository.GetAll().ToList();
        }

        public IList<Qualification> getQualificationByproblemTypeId(int id)
        {
            return problemTypeQualificationRepository.GetAll().Where(pr => pr.ProblemTypeId == id).Select(pq => pq.Qualification).ToList();
        }

        public void updateProblemType(int id, int defaultPriority)
        {
           repository.updateProblemType(id, defaultPriority);
        }
    }
}

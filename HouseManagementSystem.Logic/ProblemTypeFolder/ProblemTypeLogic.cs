using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.ProblemTypeQualificationFolder;
using HouseManagementSystem.Repository.ProblemTypeRequiredInformationTypeFolder;
using HouseManagementSystem.Repository.RequiredInformationTypeFolder;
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
        IProblemRepository ProblemRepository;
        IProblemTypeRequiredInformationTypeRepository RequiredInformationRepository;
        public ProblemTypeLogic(IProblemTypeRepository repository, 
            IProblemTypeQualificationRepository problemTypeQualificationRepository,
            IProblemRepository ProblemRepository, IProblemTypeRequiredInformationTypeRepository RequiredInformationRepository)
        {
              this.repository = repository;
            this.problemTypeQualificationRepository = problemTypeQualificationRepository;
            this.ProblemRepository  = ProblemRepository;
            this.RequiredInformationRepository = RequiredInformationRepository;
        }
        public void addProblemType(ProblemType problemType)
        {
            repository.addProblemType(problemType);
        }

        public void addQualificationToProblemType(int problemTypeId, int qualificationId)
        {
            ProblemTypeQualification problemTypeQualification = new ProblemTypeQualification() {ProblemTypeId = problemTypeId, QualificationId = qualificationId };
            problemTypeQualificationRepository.addProblemTypeQualification(problemTypeQualification);
        }

        public void addRequerdInformationTypeToProblemType(int problemTypeId, int requiredInformationTypeId)
        {
            ProblemTypeRequiredInformationType? problemTypeRequiredInformationType = new ProblemTypeRequiredInformationType() { ProblemTypeId = problemTypeId, RequiredInformationTypeId = requiredInformationTypeId };
            RequiredInformationRepository.addProblemTypeRequiredInformationType(problemTypeRequiredInformationType);
        }

        public void deleteProblemType(int id)
        {
           repository.deleteProblemType(id);
        }

        public void deleteQualificationToProblemType(int problemTypeId, int qualificationId)
        {
            ProblemTypeQualification? problemTypeQualification = problemTypeQualificationRepository.GetAll().Where(pq => pq.ProblemTypeId == problemTypeId && pq.QualificationId == qualificationId).FirstOrDefault();
            problemTypeQualificationRepository.deleteProblemTypeQualification(problemTypeQualification.ProblemTypeQualificationId);
        }

        public void deleteRequerdInformationTypeToProblemType(int problemTypeId, int requiredInformationTypeId)
        {
            ProblemTypeRequiredInformationType? problemTypeRequiredInformationType = RequiredInformationRepository.GetAll().Where(r => r.ProblemTypeId == problemTypeId && r.RequiredInformationTypeId == requiredInformationTypeId).FirstOrDefault();
            RequiredInformationRepository.deleteProblemTypeRequiredInformationType(problemTypeRequiredInformationType.ProblemTypeRequiredInformationTypeId);
        }

        public IList<Problem> GetProblemsOfproblemType(int id)
        {
            return ProblemRepository.GetAll().Where(p => p.ProblemTypeId == id).ToList();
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

        public IList<RequiredInformationType> RItOfProblemType(int id)
        {
            return RequiredInformationRepository.GetAll().Where(r => r.ProblemTypeId == id).Select(rq => rq.RequiredInformationType).ToList();
        }

        public void updateProblemType(int id, int defaultPriority)
        {
           repository.updateProblemType(id, defaultPriority);
        }
    }
}

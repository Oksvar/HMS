using HouseManagementSystem.Logic.ProblemLogic;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FlatTenantFolder;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.ProblemTypeFolder;
using HouseManagementSystem.Repository.TenantFolder;
using Microsoft.EntityFrameworkCore;

namespace HouseManagementSystem.Logic.ProblemFolder
{
    public class ProblemLogic : IProblemLogic
    {
        IProblemRepository repository;
        IHouseRepository houseRepository;
        ITenantRepository tenantRepository;
        IProblemTypeRepository problemTypeRepository;
        IFlatRepository flatRepository;
        IFlatTenantRepository flatTenantRepository;
        public ProblemLogic(IProblemRepository repository, IHouseRepository houseRepository, ITenantRepository tenantRepository, IProblemTypeRepository problemTypeRepository, IFlatRepository flatRepository, IFlatTenantRepository flatTenantRepository)
        {
            this.repository = repository;
            this.houseRepository = houseRepository;
            this.tenantRepository = tenantRepository;
            this.problemTypeRepository = problemTypeRepository;
            this.flatRepository = flatRepository;
            this.flatTenantRepository = flatTenantRepository;
        }
        public void addProblem(Problem problem)
        {
            repository.addProblem(problem);
        }

        public void deleteProblem(int id)
        {
            repository.deleteProblem(id);
        }

        public Problem getProblemById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Problem> getProblems()
        {
            return repository.GetAll().ToList();
        }

        public async Task<IList<ActiveProblemsDTO>> GetProblemsClearInfoByHouseId(int houseId)
        {

            var problems = repository.GetAll()
        .Where(p => p.HouseId == houseId).Where(p => p.MaintenanceWorks.Count()==0 || p.MaintenanceWorks.Any(y => y.Status != Enums.WorkStatus.Completed))
        .ToList();
            var houses = houseRepository.GetAll().ToList();
            var tenants = tenantRepository.GetAll().ToList();

            var result = problems.Select(p => new ActiveProblemsDTO
            {
                ProblemId = p.ProblemId,
                Priority = p.Priority,
                Title = p.Title,
                Description = p.Description,
                ProblemTypeId = p.ProblemTypeId,
                CreatorName = tenants.FirstOrDefault(t => t.tenantId == p.CreatorId)?.Name ?? "Unknown",
                HouseAddress = houses.FirstOrDefault(h => h.HouseId == p.HouseId)?.Address ?? "Unknown"
            }).ToList();

            return await Task.FromResult(result);

        }

        public void updateProblem(int id, int priority, string title, string description)
        {
            repository.updateProblem(id, priority, title, description);
        }

        public async Task<ProblemDetailsDTO?> GetDetailsByProblemId(int problemId)
        {
            var problem = await repository.GetAll()
        .FirstOrDefaultAsync(p => p.ProblemId == problemId);

            if (problem == null) return null;

            var tenant = await tenantRepository.GetAll()
                .FirstOrDefaultAsync(t => t.tenantId == problem.CreatorId);

            var house = await houseRepository.GetAll()
                .FirstOrDefaultAsync(h => h.HouseId == problem.HouseId);

            var problemType = await problemTypeRepository.GetAll()
                .FirstOrDefaultAsync(pt => pt.ProblemTypeId == problem.ProblemTypeId);

            Flat? flat = null;
            if (tenant != null)
            {
                flat = await flatTenantRepository.GetAll()
                    .Where(ft => ft.TenantId == tenant.tenantId)
                    .Select(ft => ft.Flat)
                    .FirstOrDefaultAsync();
            }

            return new ProblemDetailsDTO
            {
                problem = problem,
                tenant = tenant,
                house = house,
                problemType = problemType,
                flat = flat
            };

        }
    }
}

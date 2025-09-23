using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using HouseManagementSystem.Repository.EquipmentFolder;
using HouseManagementSystem.Repository.MaintananceContactFolder;
using HouseManagementSystem.Repository.MaintananceWorkHouseFolder;
using HouseManagementSystem.Repository.MaintenanceWorkFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.RenovationNeedFolder;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Logic.MaintenanceWorkFolder
{
    public class MaintenanceWorkLogic : IMaintenanceWorkLogic
    {
        IMaintenanceWorkRepository repository;
        IProblemRepository problemRepository;
        IEquipmentRepository equipmentRepository;
        IMaintenanceContactContactRepository maintenanceContactRepository;
        IRenovationNeedRepository renovationNeedRepository;
        IMaintananceWorkHouseRepository maintenanceWorkHouseRepository;
        public MaintenanceWorkLogic(IMaintenanceWorkRepository repository, IProblemRepository problemRepository, IEquipmentRepository equipmentRepository, IMaintenanceContactContactRepository maintenanceContactRepository, IRenovationNeedRepository renovationNeedRepository, IMaintananceWorkHouseRepository maintenanceWorkHouseRepository)
        {
            this.repository = repository;
            this.problemRepository = problemRepository;
            this.equipmentRepository = equipmentRepository;
            this.maintenanceContactRepository = maintenanceContactRepository;
            this.renovationNeedRepository = renovationNeedRepository;
            this.maintenanceWorkHouseRepository = maintenanceWorkHouseRepository;
        }
        public void addMaintenanceWork(MaintenanceWork maintenanceWork)
        {
            repository.addMaintenanceWork(maintenanceWork);
        }

        public void assignMaintenanceWorkToHouse(int MCid, int houseId)
        {
            MaintenanceWorkHouse maintenanceWorkHouse = new MaintenanceWorkHouse() { MaintenanceWorkId = MCid, HouseId = houseId };
            maintenanceWorkHouseRepository.addMaintenanceWorkHouse(maintenanceWorkHouse);
        }

        public void deleteMaintenanceWork(int id)
        {
            repository.deleteMaintenanceWork(id);
        }

        public async Task<IList<MaintenanceWorkDTO>> GetMaintenanceWorkAsync(int houseId)
        {
            var workHouseLinks = await maintenanceWorkHouseRepository.GetAll()
        .Include(mwh => mwh.MaintenanceWork)
            .ThenInclude(w => w.Problem)
        .Include(mwh => mwh.MaintenanceWork)
            .ThenInclude(w => w.Equipment)
        .Include(mwh => mwh.MaintenanceWork)
            .ThenInclude(w => w.MaintenanceContact)
        .Include(mwh => mwh.MaintenanceWork)
            .ThenInclude(w => w.RenovationNeed)
        .Where(mwh => mwh.HouseId == houseId)
        .ToListAsync();

            var result = workHouseLinks
                .Where(link => link.MaintenanceWork != null)
                .Select(link => new MaintenanceWorkDTO
                {
                    WorkId = link.MaintenanceWork.WorkId,
                    StartTime = link.MaintenanceWork.StartDate,
                    EndTime = link.MaintenanceWork.EndDate,
                    EquipmentName = link.MaintenanceWork.Equipment?.Name ?? string.Empty,
                    ProblemId = link.MaintenanceWork.ProblemId,
                    ProblemTitle = link.MaintenanceWork.Problem?.Title ?? string.Empty,
                    ContactId = link.MaintenanceWork.MaintenanceContactId,
                    ContactName = link.MaintenanceWork.MaintenanceContact?.Name ?? string.Empty,
                    RenovationNeedId = link.MaintenanceWork.RenovationNeedId,
                    RenovationName = link.MaintenanceWork.RenovationNeed?.Name ?? string.Empty,
                    IsCompleted = link.MaintenanceWork.Status
                })
                .ToList();

            return result;
        }

        public MaintenanceWork getMaintenanceWorkById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<MaintenanceWork> getMaintenanceWorks()
        {
            return repository.GetAll().ToList();
        }

        public void updateMaintenanceWork(int id, WorkStatus status)
        {
            repository.updateMaintenanceWork(id, status);
        }
    }
}

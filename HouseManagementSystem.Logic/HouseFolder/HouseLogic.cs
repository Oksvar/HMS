using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.EquipmentFolder;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FloorFolder;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.HouseKeeperFolder;
using HouseManagementSystem.Repository.HouseRepresentativeFolder;
using HouseManagementSystem.Repository.KeeperFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.RenovationNeedFolder;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Logic.HouseFolder
{
    public class HouseLogic : IHouseLogic
    {
        IHouseRepository repository;
        IFlatRepository flatRepository;
        IFloorRepository floorRepository;
        IEquipmentRepository equipmentRepository;
        IProblemRepository problemRepository;
        IRenovationNeedRepository renovationNeedRepository;
        IHouseKeeperRepository housekeeperRepository;
        IHouseRepresentativeRepository representativeRepository;
        public HouseLogic(IHouseRepository repository, IFlatRepository flatRepository,
                        IFloorRepository floorRepository, IEquipmentRepository equipmentRepository,
                        IProblemRepository problemRepository, IRenovationNeedRepository renovationNeedRepository,
                        IHouseKeeperRepository housekeeperRepository, IHouseRepresentativeRepository representativeRepository)
        {
           this.repository = repository;
           this.flatRepository = flatRepository;
           this.floorRepository = floorRepository;
            this.equipmentRepository = equipmentRepository;
            this.problemRepository = problemRepository;
            this.renovationNeedRepository = renovationNeedRepository;
            this.housekeeperRepository = housekeeperRepository;
            this.representativeRepository = representativeRepository;
        }
        public void addHouse(House house, int floors)
        {
            repository.addHouse(house);
            for (int i = 0; i <= floors; i++)
            {
                floorRepository.Add(new Floor() { HouseId = house.HouseId, Staircase = "A", FloorNumber = i });
            }
        }

        public void addKeeperToHouse(int houseId, int keeperId)
        {
            HouseKeeper houseKeeper = new HouseKeeper() { HouseId = houseId, KeeperId = keeperId };
            housekeeperRepository.addHouseKeeper(houseKeeper);
        }

        public void addRepresentativeToHouse(int houseId, int representativeId)
        {
            HouseRepresentative houseRepresentative = new HouseRepresentative() { HouseId = houseId, RepresentativeId = representativeId };
            representativeRepository.addHouseRepresentative(houseRepresentative);
        }

        public void deleteHouse(int id)
        {
            repository.deleteHouse(id);
        }

        public IList<Equipment> getEquipmentOfTheHouse(int id)
        {
            return equipmentRepository.GetAll().Where(e => e.HouseId == id).ToList();
        }

        public IList<Flat> getFlatsByHouseId(int id)
        {
            return flatRepository.GetAll().Where(f => f.HouseId == id).ToList();
        }

        public IList<Floor> getFloorByHouseId(int id)
        {
            return floorRepository.GetAll().Where(f => f.HouseId == id).ToList();
        }

        public House getHouseById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<House> getHouses()
        {
           return repository.GetAll().ToList();
        }

        public IList<Keeper> getKeepersOfTheHouse(int id)
        {
            return housekeeperRepository.GetAll().Where(ft => ft.HouseId == id).Select(ft => ft.Keeper).ToList();
        }

        public IList<Problem> getProblemsOftheHouse(int id)
        {
            return problemRepository.GetAll().Where(p => p.HouseId == id).ToList();
        }

        public IList<RenovationNeed> GetRenovationNeedsOfTheHouse(int id)
        {
            var renovationsForHouse = renovationNeedRepository.GetAll().Where(r => r.HouseId == id).ToList();
            return renovationsForHouse.Where(x => x.MaintenanceWorks.Count()==0 || x.MaintenanceWorks.Any(y => y.Status != WorkStatus.Completed)).ToList();
        }

        public IList<Representative> getRepresentativesOfTheHouse(int id)
        {
            return representativeRepository.GetAll().Where(ft => ft.HouseId == id).Select(ft => ft.Representative).ToList();
        }

        public void removeKeeperFromHouse(int houseId, int keeperId)
        {
            HouseKeeper? houseKeeper = housekeeperRepository.GetAll().Where(hk => hk.HouseId == houseId && hk.KeeperId == keeperId).FirstOrDefault();
            housekeeperRepository.deleteHouseKeeper(houseKeeper.HouseKeeperId);
        }

        public void removeRepresentativeFromHouse(int houseId, int representativeId)
        {
            HouseRepresentative? houseRepresentative = representativeRepository.GetAll().Where(hr => hr.HouseId == houseId && hr.RepresentativeId == representativeId).FirstOrDefault();
            representativeRepository.deleteHouseRepresentative(houseRepresentative.HouseRepId);
        }

        public void updateHouse(int id, string address, string HRSZ)
        {
            repository.updateHouse(id, address, HRSZ);
        }
    }
}

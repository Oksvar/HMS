using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using HouseManagementSystem.Repository.EquipmentFolder;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FloorFolder;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.HouseKeeperFolder;
using HouseManagementSystem.Repository.HouseRepresentativeFolder;
using HouseManagementSystem.Repository.KeeperFolder;
using HouseManagementSystem.Repository.ProblemFolder;
using HouseManagementSystem.Repository.RenovationNeedFolder;
using HouseManagementSystem.Repository.RepresentativeFolder;
using HouseManagementSystem.Repository.TenantFolder;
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
        ITenantRepository tenantRepository;
        IKeeperRepository keeperRepository;
        IRepresentativeRepository representativeRepositoryMain;
        public HouseLogic(IHouseRepository repository, IFlatRepository flatRepository,
                        IFloorRepository floorRepository, IEquipmentRepository equipmentRepository,
                        IProblemRepository problemRepository, IRenovationNeedRepository renovationNeedRepository,
                        IHouseKeeperRepository housekeeperRepository, IHouseRepresentativeRepository representativeRepository, ITenantRepository tenantRepository, IKeeperRepository keeperRepository, IRepresentativeRepository representativeRepositoryMain)
        {
            this.repository = repository;
            this.flatRepository = flatRepository;
            this.floorRepository = floorRepository;
            this.equipmentRepository = equipmentRepository;
            this.problemRepository = problemRepository;
            this.renovationNeedRepository = renovationNeedRepository;
            this.housekeeperRepository = housekeeperRepository;
            this.representativeRepository = representativeRepository;
            this.tenantRepository = tenantRepository;
            this.keeperRepository = keeperRepository;
            this.representativeRepositoryMain = representativeRepositoryMain;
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

        public IList<ResidentsAndStaffDTO> getResidentsAndStaffDTO()
        {
            ResidentsAndStaffDTO MapToDto(dynamic person, RoleType roleType, string IdProperty)
            {
                return new ResidentsAndStaffDTO
                {
                    Id = (int)person.GetType().GetProperty(IdProperty)!.GetValue(person)!,
                    Name = person.Name,
                    Phone = person.Phone,
                    DateOfBirth = person.DateOfBirth,
                    Email = person.Email,
                    Comment = person.Comment,
                    RoleType = roleType
                };
            }

            var tenants = tenantRepository.GetAll().AsEnumerable()
                .Select(t => MapToDto(t, RoleType.Tenant, nameof(t.tenantId)));

            var keepers = keeperRepository.GetAll().AsEnumerable()
                .Select(k => MapToDto(k, RoleType.Keeper, nameof(k.KeeeperId)));

            var representatives = representativeRepositoryMain.GetAll().AsEnumerable()
                .Select(r => MapToDto(r, RoleType.Representative, nameof(r.RepresentativeId)));

            return tenants.Union(keepers).Union(representatives).ToList();

            //var tenants = tenantRepository.GetAll().Select(t => new ResidentsAndStaffDTO
            //{
            //    Id = t.tenantId,
            //    Name = t.Name,
            //    Phone = t.Phone,
            //    DateOfBirth = t.DateOfBirth,
            //    Email = t.Email,
            //    Comment = t.Comment,
            //    RoleType = RoleType.Tenant
            //}).ToList();
            //var keepers = keeperRepository.GetAll().Select(k => new ResidentsAndStaffDTO
            //{
            //    Id = k.KeeeperId,
            //    Name = k.Name,
            //    Phone = k.Phone,
            //    DateOfBirth = k.DateOfBirth,
            //    Email = k.Email,
            //    Comment = k.Comment,
            //    RoleType = RoleType.Keeper
            //}).ToList();
            //var representatives = representativeRepositoryMain.GetAll().Select(r => new ResidentsAndStaffDTO
            //{
            //    Id = r.RepresentativeId,
            //    Name = r.Name,
            //    Phone = r.Phone,
            //    DateOfBirth = r.DateOfBirth,
            //    Email = r.Email,
            //    Comment = r.Comment,
            //    RoleType = RoleType.Representative
            //}).ToList();

            //var result = tenants
            //    .Union(keepers)
            //    .Union(representatives)
            //    .ToList();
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

        public ResidentsAndStaffDTO GetResidentAndStaffDTOById(int residentId, RoleType roleType)
        {
            ResidentsAndStaffDTO MapToDto(dynamic person, RoleType roleType, string IdProperty)
            {
                return new ResidentsAndStaffDTO
                {
                    Id = (int)person.GetType().GetProperty(IdProperty)!.GetValue(person)!,
                    Name = person.Name,
                    Phone = person.Phone,
                    DateOfBirth = person.DateOfBirth,
                    Email = person.Email,
                    Comment = person.Comment,
                    RoleType = roleType
                };
            }
            switch (roleType)
            {
                case RoleType.Tenant:
                    var tenant = tenantRepository.GetAll()
                        .FirstOrDefault(t => t.tenantId == residentId);
                    if (tenant != null)
                        return MapToDto(tenant, RoleType.Tenant, nameof(tenant.tenantId));
                    break;

                case RoleType.Keeper:
                    var keeper = keeperRepository.GetAll()
                        .FirstOrDefault(k => k.KeeeperId == residentId);
                    if (keeper != null)
                        return MapToDto(keeper, RoleType.Keeper, nameof(keeper.KeeeperId));
                    break;

                case RoleType.Representative:
                    var rep = representativeRepositoryMain.GetAll()
                        .FirstOrDefault(r => r.RepresentativeId == residentId);
                    if (rep != null)
                        return MapToDto(rep, RoleType.Representative, nameof(rep.RepresentativeId));
                    break;
            }
            return null;
        }
    }
}

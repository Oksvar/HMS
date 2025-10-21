using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Logic.HouseFolder
{
    public interface IHouseLogic
    {
        void addHouse(House house, int floors);
        void deleteHouse(int id);
        void updateHouse(int id, string address, string HRSZ);
        House getHouseById(int id);
        IList<House> getHouses();
        IList<Flat> getFlatsByHouseId(int id);
        IList<Floor> getFloorByHouseId(int id);
        IList<Equipment> getEquipmentOfTheHouse(int id);
        IList<Problem> getProblemsOftheHouse(int id);
        IList<Keeper> getKeepersOfTheHouse(int id);
        IList<Representative> getRepresentativesOfTheHouse(int id);
        IList<RenovationNeed> GetRenovationNeedsOfTheHouse(int id);
        void addKeeperToHouse(int houseId, int keeperId);
        void removeKeeperFromHouse( int houseId, int keeperId);
        void addRepresentativeToHouse(int houseId, int representativeId);
        void removeRepresentativeFromHouse(int houseId, int representativeId);
        IList<ResidentsAndStaffDTO> getResidentsAndStaffDTO();
        ResidentsAndStaffDTO GetResidentAndStaffDTOById(int residentId, RoleType roleType);
    }
}

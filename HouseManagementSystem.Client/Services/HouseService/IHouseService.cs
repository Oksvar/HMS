using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using static HouseManagementSystem.Models.Enums;

namespace HouseManagementSystem.Client.Services.HouseService
{
    public interface IHouseService
    {
        List<House> Houses { get; set; }
        IEnumerable<ResidentsAndStaffDTO> residentsAndStaff { get; set; }
        Task GetHouses();
        Task GetResidentsAndStaff();
        Task<ResidentsAndStaffDTO> GetResidentsAndStaffById(int residentId, RoleType roletype);
        Task<House> GetOneHouse(int houseId);
        Task<bool> CreateHouse(HouseCreationDTO house);
        Task UpdateHouse(House house);
        Task DeleteHouse(int houseId);
        Task<List<Representative>> getRepresentativesByHouseId(int houseId);
        Task<List<Keeper>> getKeeperByHouseId(int houseId);
        Task<List<Floor>> getFloorsByHouseId(int houseId);
        Task<List<Equipment>> getEquipmentByHouseId(int houseId);
        Task<bool> addRepresentativeToHouse(int houseId, int representativeId);
        Task<bool> addKeeperToHouse(int houseId, int keeperId);
        Task<bool> DeleteRepHouseConnection(int houseId, int representativeId);
        Task<bool> DeleteKeeperHouseConnection(int houseId, int representativeId);
        Task<List<Flat>> getFlatsByHouseId(int houseId);
        Task<List<ActiveProblemsDTO>> getProblemsByHouseId(int houseId);
    }
}

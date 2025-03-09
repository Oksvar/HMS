using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;

namespace HouseManagementSystem.Client.Services.HouseService
{
    public interface IHouseService
    {
        List<House> Houses { get; set; }
        Task GetHouses();
        Task<House> GetOneHouse(int houseId);
        Task<bool> CreateHouse(HouseCreationDTO house);
        Task UpdateHouse(House house);
        Task DeleteHouse(int houseId);
        Task<IList<Representative>> getRepresentativesByHouseId(int houseId);
        Task<IList<Keeper>> getKeeperByHouseId(int houseId);
        Task<IList<Floor>> getFloorsByHouseId(int houseId);
        Task<IList<Equipment>> getEquipmentByHouseId(int houseId);
        Task<bool> addRepresentativeToHouse(int houseId, int representativeId);
        Task<bool> addKeeperToHouse(int houseId, int keeperId);
        Task<bool> DeleteRepHouseConnection(int houseId, int representativeId);
        Task<bool> DeleteKeeperHouseConnection(int houseId, int representativeId);
        Task<IList<Flat>> getFlatsByHouseId(int houseId);
    }
}

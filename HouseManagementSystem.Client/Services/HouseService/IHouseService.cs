using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.HouseService
{
    public interface IHouseService
    {
        List<House> Houses { get; set; }
        Task GetHouses();
        Task<House> GetOneHouse(int houseId);
        Task<bool> CreateHouse(House house);
        Task UpdateHouse(House house);
        Task DeleteHouse(int houseId);
        Task<IList<Representative>> getRepresentativesByHouseId(int houseId);
        Task<IList<Keeper>> getKeeperByHouseId(int houseId);
    }
}

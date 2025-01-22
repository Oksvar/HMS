using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.KeeperService
{
    public interface IKeeperService
    {
        List<Keeper> Keepers { get; set; }
        Task GetKeepers();
        Task<Keeper> GetOnekeeper(int keeperId);
        Task<bool> CreateKeeper(Keeper keeper);
        Task UpdateKeeper(Keeper keeper);
        Task DeleteKeeper(int keeperId);
    }
}

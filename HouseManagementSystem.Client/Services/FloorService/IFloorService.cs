using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.FloorService
{
    public interface IFloorService
    {
        List<Floor> Floors { get; set; }
        Task GetFloors();
        Task<Floor> GetOneFloor(int floorId);
        Task<bool> CreateFloor(Floor floor);
        Task UpdateFloor(Floor floor);
        Task DeleteFloor(int floorId);
    }
}

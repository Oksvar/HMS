using HouseManagementSystem.Models;

namespace HouseManagementSystem.Client.Services.EquipmentService
{
    public interface IEquipmentService
    {
        List<Equipment> Equipments { get; set; }
        Task GetEquipments();
        Task<Equipment> GetOneEquipment(int id);
        Task<bool> CreateEquipment(Equipment equipment);
        Task UpdateEquipment(Equipment equipment);
        Task DeleteEquipment(int id);

    }
}

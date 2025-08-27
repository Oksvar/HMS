using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.EquipmentFolder
{
    public interface IEquipmentRepository : IRepository<Equipment>
    {
        void addEquipment(Equipment equipment);
        void updateEquipment(int id, string name, string description, string serialNumber, int maintenancePeriod, DateTime? lastChecked, int? FloorId);
        void deleteEquipment(int id);
    }
}

using HouseManagementSystem.Client.Pages.Equipment;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.EquipmentFolder
{
    public interface IEquipmentLogic
    {
        void addEquipment(Equipment equipment);

        void removeEquipment(int id);
        void updateEquipment(int id, string name, string description, string serialNumber, int maintenancePeriod, DateTime? lastChecked, int? FloorId);
        Equipment getEquipmentById(int id);
        IList<Equipment> getEquipments();
    }
}

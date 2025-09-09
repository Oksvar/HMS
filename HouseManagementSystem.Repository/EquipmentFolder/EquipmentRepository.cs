using HouseManagementSystem.Client.Pages.Equipment;
using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.EquipmentFolder
{
    public class EquipmentRepository : Repository<Equipment>, IEquipmentRepository
    {
        public EquipmentRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addEquipment(Equipment equipment)
        {
            dBContextManagement.Equipments.Add(equipment);
            dBContextManagement.SaveChanges();
        }

        public void deleteEquipment(int id)
        {
            dBContextManagement.Equipments.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override Equipment GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.EquipmentId == id);
        }

        public void updateEquipment(int id, string name, string description, string serialNumber, int maintenancePeriod, DateTime? lastChecked, int? FloorId)
        {
            var equipment = GetOne(id);
            equipment.Name = name;
            equipment.Description = description;
            equipment.SerialNumber = serialNumber;
            equipment.MaintenancePeriodInDays = maintenancePeriod;
            equipment.LastChecked = lastChecked;
            equipment.FloorId = FloorId;
            dBContextManagement.SaveChanges();
        }
    }
}

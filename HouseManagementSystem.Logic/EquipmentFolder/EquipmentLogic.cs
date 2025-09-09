using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.EquipmentFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.EquipmentFolder
{
    public class EquipmentLogic : IEquipmentLogic
    {
        IEquipmentRepository equpmentRepository;

        public EquipmentLogic(IEquipmentRepository equpmentRepository)
        {
            this.equpmentRepository = equpmentRepository;
        }
        public void addEquipment(Equipment equipment)
        {
            equpmentRepository.addEquipment(equipment);
        }

        public Equipment getEquipmentById(int id)
        {
            return equpmentRepository.GetOne(id);
        }

        public IList<Equipment> getEquipments()
        {
            return equpmentRepository.GetAll().ToList();
        }

        public void removeEquipment(int id)
        {
            equpmentRepository.deleteEquipment(id);
        }

        public void updateEquipment(int id, string name, string description, string serialNumber, int maintenancePeriod, DateTime? lastChecked, int? floorId)
        {
            equpmentRepository.updateEquipment(id, name, description, serialNumber, maintenancePeriod, lastChecked, floorId);
        }
    }
}

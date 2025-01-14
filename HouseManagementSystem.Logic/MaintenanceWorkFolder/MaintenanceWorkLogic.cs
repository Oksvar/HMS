using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.MaintenanceWorkFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.MaintenanceWorkFolder
{
    public class MaintenanceWorkLogic : IMaintenanceWorkLogic
    {
        IMaintenanceWorkRepository repository;
        public MaintenanceWorkLogic(IMaintenanceWorkRepository repository)
        {
            this.repository = repository;
        }
        public void addMaintenanceWork(MaintenanceWork maintenanceWork)
        {
            repository.addMaintenanceWork(maintenanceWork);
        }

        public void deleteMaintenanceWork(int id)
        {
            repository.deleteMaintenanceWork(id);
        }

        public MaintenanceWork getMaintenanceWorkById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<MaintenanceWork> getMaintenanceWorks()
        {
            return repository.GetAll().ToList();
        }

        public void updateMaintenanceWork(int id, DateTime? start, DateTime end)
        {
            repository.updateMaintenanceWork(id, start, end);
        }
    }
}

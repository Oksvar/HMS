using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.FloorFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.FloorFolder
{
    public class FloorLogic : IFloorLogic
    {
        IFloorRepository repository;
        IFlatRepository flatRepository;

        public FloorLogic(IFloorRepository repository, IFlatRepository flatRepository)
        {
            this.repository = repository;
            this.flatRepository = flatRepository;
        }
        public void addFloor(Floor floor)
        {
           repository.addFloor(floor);
        }

        public void deleteFloor(int id)
        {
            repository.removeFloor(id);
        }

        public Floor getFloorById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Floor> getFloors()
        {
            return repository.GetAll().ToList();
        }

        public void updateFloor(int id, string staircase, int floorNumber)
        {
            repository.updateFloor(id, staircase, floorNumber);
        }

        IList<Flat> IFloorLogic.getFlatsOfFloor(int floorid)
        {
            return flatRepository.GetAll().Where(flat => flat.FloorId == floorid).ToList();
        }
    }
}

using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.FloorFolder
{
    public interface IFloorLogic
    {
        void addFloor(Floor floor);
        void deleteFloor(int id);
        void updateFloor(int id, string staircase, int floorNumber);
        Floor getFloorById(int id);
        IList<Floor> getFloors();
        IList<Flat> getFlatsOfFloor(int floorid);
    }
}

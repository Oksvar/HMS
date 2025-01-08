using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.FloorFolder
{
    public interface IFloorRepository : IRepository<Floor>
    {
        void addFloor(Floor floor);
        void removeFloor(int id);
        void updateFloor(int id, string staircase, int floorNumber);
    }
}

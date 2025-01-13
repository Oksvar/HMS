using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.FloorFolder
{
    public class FloorRepository : Repository<Floor>, IFloorRepository
    {
        public FloorRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addFloor(Floor floor)
        {
            dBContextManagement.Floors.Add(floor);
            dBContextManagement.SaveChanges();
        }

        public override Floor GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.FloorId == id);
        }

        public void removeFloor(int id)
        {
            dBContextManagement.Floors.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public void updateFloor(int id, string staircase, int floorNumber)
        {
            var floor = GetOne(id);
            floor.Staircase = staircase;
            floor.FloorNumber = floorNumber;
            dBContextManagement.SaveChanges();
        }
    }
}

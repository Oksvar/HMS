using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.HouseFolder
{
    public class HouseRepository : Repository<House>, IHouseRepository
    {
        public HouseRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addHouse(House house)
        {
            dBContextManagement.Houses.Add(house);
            dBContextManagement.SaveChanges();
        }

        public void deleteHouse(int id)
        {
            dBContextManagement.Houses.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override House GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.HouseId == id);
        }

        public void updateHouse(int id, string address, string HRSZ)
        {
            var house = GetOne(id);
            house.HouseId = id;
            house.Address = address;
            house.HRSZ = HRSZ;
            dBContextManagement.SaveChanges();
        }
    }
}

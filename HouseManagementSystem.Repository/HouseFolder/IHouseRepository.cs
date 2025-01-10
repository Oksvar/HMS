using System;
using System.Collections.Generic;
using HouseManagementSystem.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.HouseFolder
{
    public interface IHouseRepository : IRepository<House>
    {
        void addHouse(House house);
        void deleteHouse(int id);
        void updateHouse(int id, string address, string HRSZ);
    }
}

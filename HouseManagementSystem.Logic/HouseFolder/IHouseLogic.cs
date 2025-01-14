using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.HouseFolder
{
    public interface IHouseLogic
    {
        void addHouse(House house);
        void deleteHouse(int id);
        void updateHouse(int id, string address, string HRSZ);
        House getHouseById(int id);
        IList<House> getHouses();
        IList<Flat> getFlatsByHouseId(int id);
    }
}

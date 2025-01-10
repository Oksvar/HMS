using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.HouseFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.HouseFolder
{
    public class HouseLogic : IHouseLogic
    {
        IHouseRepository repository;
        public HouseLogic(IHouseRepository repository)
        {
           this.repository = repository;
        }
        public void addHouse(House house)
        {
            repository.addHouse(house);
        }

        public void deleteHouse(int id)
        {
            repository.deleteHouse(id);
        }

        public House getHouseById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<House> getHouses()
        {
           return repository.GetAll().ToList();
        }

        public void updateHouse(int id, string address, string HRSZ)
        {
            repository.updateHouse(id, address, HRSZ);
        }
    }
}

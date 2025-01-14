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
        IFlatRepository flatRepository;
        public HouseLogic(IHouseRepository repository, IFlatRepository flatRepository)
        {
           this.repository = repository;
           this.flatRepository = flatRepository;
        }
        public void addHouse(House house)
        {
            repository.addHouse(house);
        }

        public void deleteHouse(int id)
        {
            repository.deleteHouse(id);
        }

        public IList<Flat> getFlatsByHouseId(int id)
        {
            return flatRepository.GetAll().Where(f => f.HouseId == id).ToList();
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

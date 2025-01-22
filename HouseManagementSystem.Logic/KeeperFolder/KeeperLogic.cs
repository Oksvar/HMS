using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.KeeperFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.KeeperFolder
{
    public class KeeperLogic : IKeeperLogic
    {
        IKeeperRepository repository;
        public KeeperLogic(IKeeperRepository repository)
        {
            this.repository = repository;    
        }
        public void addKeeper(Keeper keeper)
        {
            repository.addKeeper(keeper);
        }

        public void deleteKeeper(int id)
        {
            repository.deleteKeeper(id);
        }

        public Keeper getKeeperById(int id)
        {
            return repository.GetOne(id);
        }

        public IList<Keeper> getKeepers()
        {
            return repository.GetAll().ToList();
        }

        public void updateKeeper(int id, string name, DateTime dateofBirth, string email, string phone, string comment)
        {
            repository.updateKeeper(id, name, dateofBirth, email, phone, comment);
        }
    }
}

using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.KeeperFolder
{
    public interface IKeeperLogic
    {
        void addKeeper(Keeper keeper);

        void deleteKeeper(int id);
        void updateKeeper(int id, string name, DateTime dateofBirth, string email, string phone, string comment);
        Keeper getKeeperById(int id);
        IList<Keeper> getKeepers();
    }
}

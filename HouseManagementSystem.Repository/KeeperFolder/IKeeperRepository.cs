using HouseManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.KeeperFolder
{
    public interface IKeeperRepository : IRepository<Keeper>
    {
        void addKeeper(Keeper keeper);
        void deleteKeeper(int id);
        void updateKeeper(int id, string name, DateTime dateofBirth, string email, string phone, string comment);
    }
}

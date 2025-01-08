using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.KeeperFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.HouseKeeperFolder
{
    public interface IHouseKeeperRepository : IRepository<HouseKeeper>
    {
        void addHouseKeeper(HouseKeeper houseKeeper);
        void deleteHouseKeeper(int id);
        
        IHouseRepository House { get; }
        IKeeperRepository Keeper { get; }

        void save();
    }
}

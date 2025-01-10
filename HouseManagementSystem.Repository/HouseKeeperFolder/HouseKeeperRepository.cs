using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.KeeperFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.HouseKeeperFolder
{
    public class HouseKeeperRepository : Repository<HouseKeeper>, IHouseKeeperRepository
    {
        private HouseRepository _houseRepository;
        private KeeperRepository _keeperRepository;
        public HouseKeeperRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IHouseRepository House { get { return _houseRepository = _houseRepository ?? new HouseRepository(dBContextManagement); } }

        public IKeeperRepository Keeper { get { return _keeperRepository = _keeperRepository ?? new KeeperRepository(dBContextManagement); } }

        public void addHouseKeeper(HouseKeeper houseKeeper)
        {
            dBContextManagement.HouseKeepers.Add(houseKeeper);
            dBContextManagement.SaveChanges();
        }

        public void deleteHouseKeeper(int id)
        {
            dBContextManagement.HouseKeepers.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override HouseKeeper GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.HouseKeeperId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

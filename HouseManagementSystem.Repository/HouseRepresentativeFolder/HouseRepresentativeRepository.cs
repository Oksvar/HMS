using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.HouseFolder;
using HouseManagementSystem.Repository.RepresentativeFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.HouseRepresentativeFolder
{
    public class HouseRepresentativeRepository : Repository<HouseRepresentative>, IHouseRepresentativeRepository
    {
        private IHouseRepository _houseRepository;
        private IRepresentativeRepository _representativeRepository;
        public HouseRepresentativeRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IHouseRepository House { get { return _houseRepository = _houseRepository ?? new HouseRepository(dBContextManagement); } }

        public IRepresentativeRepository Representative { get { return _representativeRepository = _representativeRepository ?? new RepresentativeRepository(dBContextManagement); } }

        public void addHouseRepresentative(HouseRepresentative houseRepresentative)
        {
           dBContextManagement.HouseRepresentatives.Add(houseRepresentative);
           dBContextManagement.SaveChanges();
        }

        public void deleteHouseRepresentative(int id)
        {
            dBContextManagement.HouseRepresentatives.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override HouseRepresentative GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.HouseRepId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

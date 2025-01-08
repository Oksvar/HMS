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
    public interface IHouseRepresentativeRepository : IRepository<HouseRepresentative>
    {
        void addHouseRepresentative(HouseRepresentative houseRepresentative);
        void deleteHouseRepresentative(int id);

        IHouseRepository House {  get; }

        IRepresentativeRepository Representative { get; }

        void save();
    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.DocumentFOlder;
using HouseManagementSystem.Repository.HouseFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.HouseDocuments
{
    public interface IHouseDocumentsRepository : IRepository<HouseDocument>
    {
        void addHouseDocument(HouseDocument houseDocument);

        void deleteHouseDocument(int id);

        IHouseRepository House { get; }

        IDocumentRepository Document { get; }

        void save();
    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.DocumentFOlder;
using HouseManagementSystem.Repository.FlatFolder;
using HouseManagementSystem.Repository.HouseFolder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.FlatDocumentFolder
{
    public interface IFlatDocumentRepository
    {
        void addFlatDocument(FlatDocument houseDocument);

        void deleteFlatDocument(int id);

        IFlatRepository Flat { get; }

        IDocumentRepository Document { get; }

        void save();
    }
}

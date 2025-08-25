using HouseManagementSystem.Data;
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
    public class FlatDocumentRepository : Repository<FlatDocument>, IFlatDocumentRepository
    {
        private FlatRepository flatRepository;
        private DocumentRepository documentRepository;

        public FlatDocumentRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IFlatRepository Flat { get { return flatRepository = flatRepository ?? new FlatRepository(dBContextManagement); } }

        public IDocumentRepository Document { get { return documentRepository = documentRepository ?? new DocumentRepository(dBContextManagement); } }

        public void addFlatDocument(FlatDocument flatDocument)
        {
            dBContextManagement.FlatDocuments.Add(flatDocument);
            dBContextManagement.SaveChanges();
        }

        public void deleteFlatDocument(int id)
        {
            dBContextManagement.FlatDocuments.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override FlatDocument GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.FlatDocumentId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

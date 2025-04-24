using HouseManagementSystem.Data;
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
    public class HouseDocumentsRepository : Repository<HouseDocument>, IHouseDocumentsRepository
    {
        private HouseRepository houseRepository;
        private DocumentRepository documentRepository;
        public HouseDocumentsRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public IHouseRepository House { get { return houseRepository = houseRepository ?? new HouseRepository(dBContextManagement); } }

        public IDocumentRepository Document { get { return documentRepository = documentRepository ?? new DocumentRepository(dBContextManagement); } }

        public void addHouseDocument(HouseDocument houseDocument)
        {
            dBContextManagement.HouseDocuments.Add(houseDocument);
            dBContextManagement.SaveChanges();
        }

        public void deleteHouseDocument(int id)
        {
            dBContextManagement.HouseDocuments.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override HouseDocument GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.HouseDocumentId == id);
        }

        public void save()
        {
            dBContextManagement.SaveChanges();
        }
    }
}

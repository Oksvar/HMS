using HouseManagementSystem.Data;
using HouseManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.DocumentFOlder
{
    public class DocumentRepository : Repository<DocumentS>, IDocumentRepository
    {

        public DocumentRepository(HouseManagementSystemContext managementDBContext) : base(managementDBContext)
        {
        }

        public void addDocument(DocumentS document)
        {
            dBContextManagement.Documents.Add(document);
            dBContextManagement.SaveChanges();
        }

        public void deleteDocument(int id)
        {
            dBContextManagement.Documents.Remove(GetOne(id));
            dBContextManagement.SaveChanges();
        }

        public override DocumentS GetOne(int id)
        {
            return GetAll().SingleOrDefault(x => x.DocumentId == id);
        }
    }
}

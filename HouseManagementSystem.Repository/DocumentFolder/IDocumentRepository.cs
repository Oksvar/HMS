using HouseManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Repository.DocumentFOlder
{
    public interface IDocumentRepository : IRepository<DocumentS>
    {
        void addDocument(DocumentS document);

        void deleteDocument(int id);
    }
}

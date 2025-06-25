using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.DocumentFolder
{
   public interface IDocumentLogic
    {
        void addDocument(DocumentS document);
        void deleteDocument(int id);
        DocumentS getDocumentById(int id);
        IList<DocumentS> getDocuments();
        void addHouseToDocument(int houseid, int documentid);
        IList<DocumentS> getHousesByDocumentId(int documentid);
        IList<HouseAndDocumentsDTO> GetDocumentsWithHousesAsync();
    }
}

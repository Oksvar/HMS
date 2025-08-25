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
        List<DocumentS> getDocuments();
        void addHouseToDocument(int houseid, int documentid);
        void addDocumentToFlat(int flatid, int documenttid);
        List<DocumentS> getHousesByDocumentId(int documentid);
        List<HouseDocumentsFlatsDTO> GetDocumentsWithHousesAndFlatsAsync();
        List<HouseDocumentsFlatsDTO> GetDocumentsFlatsHousesByHouseId(int houseId);
    }
}

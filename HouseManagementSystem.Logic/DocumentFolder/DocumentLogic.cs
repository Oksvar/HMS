using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using HouseManagementSystem.Repository.DocumentFOlder;
using HouseManagementSystem.Repository.HouseDocuments;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HouseManagementSystem.Logic.DocumentFolder
{
    
    public class DocumentLogic : IDocumentLogic
    {
        IDocumentRepository documentRepository;
        IHouseDocumentsRepository houseDocumentsRepository;

        public DocumentLogic(IDocumentRepository documentRepository, IHouseDocumentsRepository houseDocumentsRepository)
        {
            this.documentRepository = documentRepository;
            this.houseDocumentsRepository = houseDocumentsRepository;
        }

        public void addDocument(DocumentS document)
        {
            documentRepository.addDocument(document);
        }

        public void addHouseToDocument(int houseid, int documentid)
        {
            HouseDocument houseDocument = new HouseDocument() { HouseId = houseid, DocumentId = documentid };
            houseDocumentsRepository.addHouseDocument(houseDocument);
        }

        public void deleteDocument(int id)
        {
            documentRepository.deleteDocument(id);
        }

        public DocumentS getDocumentById(int id)
        {
            return documentRepository.GetOne(id);
        }

        public IList<DocumentS> getDocuments()
        {
            return documentRepository.GetAll().ToList();
        }

        public IList<HouseAndDocumentsDTO> GetDocumentsWithHousesAsync()
        {
            return documentRepository.GetAll()
        .Select(d => new HouseAndDocumentsDTO
        {
            document = d,
            houses = d.HouseDocuments.Select(hd => hd.House).ToList()
        })
        .ToList();
        }

        public IList<DocumentS> getHousesByDocumentId(int id)
        {
            return houseDocumentsRepository.GetAll()
                 .Where(hd => hd.HouseId == id)
                 .Select(ds => ds.Document)
                 .ToList();
        }
    }
}

using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using HouseManagementSystem.Repository.DocumentFOlder;
using HouseManagementSystem.Repository.FlatDocumentFolder;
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
        IFlatDocumentRepository flatDocumentRepository;

        public DocumentLogic(IDocumentRepository documentRepository, IHouseDocumentsRepository houseDocumentsRepository, IFlatDocumentRepository flatDocumentRepository)
        {
            this.documentRepository = documentRepository;
            this.houseDocumentsRepository = houseDocumentsRepository;
            this.flatDocumentRepository = flatDocumentRepository;
        }

        public void addDocument(DocumentS document)
        {
            documentRepository.addDocument(document);
        }

        public void addDocumentToFlat(int flatid, int documenttid)
        {
            FlatDocument flatDocument = new FlatDocument() { FlatId = flatid, DocumentId = documenttid };
            flatDocumentRepository.addFlatDocument(flatDocument);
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

        public List<DocumentS> getDocuments()
        {
            return documentRepository.GetAll().ToList();
        }

        public List<HouseDocumentsFlatsDTO> GetDocumentsWithHousesAndFlatsAsync()
        {
            return documentRepository.GetAll()
        .Select(d => new HouseDocumentsFlatsDTO
        {
            document = d,
            houses = d.HouseDocuments.Select(hd => hd.House).ToList(),

            flat = d.FlatDocuments
                      .Select(fd => fd.Flat)
                      .ToList()
        }).ToList();
        }

        public List<DocumentS> getHousesByDocumentId(int id)
        {
            return houseDocumentsRepository.GetAll()
                 .Where(hd => hd.HouseId == id)
                 .Select(ds => ds.Document)
                 .ToList();
        }
    }
}

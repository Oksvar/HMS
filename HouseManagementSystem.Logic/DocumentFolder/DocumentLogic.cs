using HouseManagementSystem.Models;
using HouseManagementSystem.Repository.DocumentFOlder;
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

        public DocumentLogic(IDocumentRepository documentRepository)
        {
            this.documentRepository = documentRepository;
        }

        public void addDocument(DocumentS document)
        {
            documentRepository.addDocument(document);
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
    }
}

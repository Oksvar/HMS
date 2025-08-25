using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components.Forms;
using System.Reflection.Metadata;

namespace HouseManagementSystem.Client.Services.DocumentService
{
    public interface IDocumentService
    {
        List<DocumentS> Documents { get; set; }
        Task<DocumentS> GetDocumentAsync(int documentId);
        Task GetDocumentsAsync();
        Task DeleteDocumentAsync(int documentId);
        Task<int> UploadDocumentAsync(IBrowserFile file);
        Task<HttpResponseMessage> DownloadFile(int documentId, string fileName);
        Task<List<DocumentS>> getDocumentsByHouseID(int documentId);
        Task <List<HouseDocumentsFlatsDTO>> GetDocumentsWithHouses();
        Task<bool> addHouseToDocument(int documentId, int houseId);
        Task<bool> addFlatToDocument(int documentId, int flatid);
        Task<List<HouseDocumentsFlatsDTO>> GetDocumentsFlatsHousesByHouseId(int houseId);
    }
}

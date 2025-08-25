using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Client.Pages.House;
using HouseManagementSystem.Client.Pages.Keeper;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using static System.Net.WebRequestMethods;

namespace HouseManagementSystem.Client.Services.DocumentService
{
    public class DocumentService : IDocumentService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration configuration;

        public DocumentService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            this.configuration = configuration;
        }

        public List<DocumentS> Documents { get; set; } = new List<DocumentS>();

        public async Task<int> UploadDocumentAsync(IBrowserFile file)
        {
            var content = new MultipartFormDataContent();

            var streamContent = new StreamContent(file.OpenReadStream(long.MaxValue));
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);

            //This is mapping with the backend do not change name "file"
            content.Add(streamContent, "file", file.Name);

            var response = await _httpClient.PostAsync(configuration["BaseAddress"] + "Document", content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<int>();
        }

        public async Task<DocumentS> GetDocumentAsync(int documentId)
        {
            return await _httpClient.GetFromJsonAsync<DocumentS>($"document/{documentId}");
        }

        public async Task GetDocumentsAsync()
        {
           Documents = new List<DocumentS>();
            try
                {
                var result = await _httpClient.GetFromJsonAsync<List<DocumentS>>(configuration["BaseAddress"] + "document");
                if (result != null)
                    Documents = result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching documents: {ex.Message}");
            }
        }

        public async Task DeleteDocumentAsync(int documentId)
        {
            var response = await _httpClient.DeleteAsync($"document/{documentId}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<HttpResponseMessage> DownloadFile(int documentId, string fileName)
        {
                var response = await _httpClient.GetAsync(configuration["BaseAddress"] + $"Document/download/{documentId}");
                response.EnsureSuccessStatusCode();
                return response;
        }

        public async Task<List<DocumentS>> getDocumentsByHouseID(int houseid)
        {
            var result = await _httpClient.GetFromJsonAsync<List<DocumentS>>(configuration["BaseAddress"] + "document/" + houseid + "/documents");
            if (result != null)
                return result;
            throw new Exception("No houses found for the given document ID.");
        }

        public async Task<List<HouseDocumentsFlatsDTO>> GetDocumentsWithHouses()
        {
            var result = await _httpClient.GetFromJsonAsync<List<HouseDocumentsFlatsDTO>>(configuration["BaseAddress"] + "Document/documents-with-houses");
            return result ?? new List<HouseDocumentsFlatsDTO>();
        }

        public async Task<bool> addHouseToDocument(int documentId, int houseId)
        {
            var responce = await _httpClient.PostAsync($"{configuration["BaseAddress"]}document/{documentId}/houses/{houseId}", null);
            return responce.IsSuccessStatusCode;
        }

        public async Task<bool> addFlatToDocument(int documentId, int flatid)
        {
            var responce = await _httpClient.PostAsync($"{configuration["BaseAddress"]}document/{documentId}/flats/{flatid}", null);
            return responce.IsSuccessStatusCode;
        }

        public async Task<List<HouseDocumentsFlatsDTO>> GetDocumentsFlatsHousesByHouseId(int houseId)
        {
            var result = await _httpClient.GetFromJsonAsync<List<HouseDocumentsFlatsDTO>>(configuration["BaseAddress"] + "document/" + houseId + "/documents-flats-houses");
            if (result != null)
                return result;
            throw new Exception("Error in GetDocumentsFlatsHousesByHouseId");
        }
    }
}

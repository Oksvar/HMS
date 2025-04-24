using HouseManagementSystem.Client.Pages.Flat;
using HouseManagementSystem.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection.Metadata;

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

        public async Task UploadDocumentAsync(MultipartFormDataContent content)
        {
            var response = await _httpClient.PostAsync("document", content);
            response.EnsureSuccessStatusCode();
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
    }
}

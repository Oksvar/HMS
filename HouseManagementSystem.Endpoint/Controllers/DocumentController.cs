using HouseManagementSystem.Endpoint.Services;
using HouseManagementSystem.Logic.DocumentFolder;
using HouseManagementSystem.Models;
using HouseManagementSystem.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace HouseManagementSystem.Endpoint.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class DocumentController : Controller
    {
        private readonly IDocumentLogic _documentLogic;
        private readonly IHubContext<SignalRHub> _hubContext;
        private readonly IWebHostEnvironment _environment;

        public DocumentController(IDocumentLogic documentLogic, IHubContext<SignalRHub> hubContext, IWebHostEnvironment environment)
        {
            this._documentLogic = documentLogic;
            this._hubContext = hubContext;
            _environment = environment;
        }
        [HttpGet("download/{id}")]
        public IActionResult DownloadDocument(int id)
        {
            var document = _documentLogic.getDocumentById(id);
            if (document == null || document.Data == null)
                return NotFound("Document not found.");

            return File(document.Data, document.ContentType, document.FileName);
        }
        [HttpGet]
        public ActionResult<IEnumerable<DocumentS>> GetDocuments()
        {
            var documents = _documentLogic.getDocuments();
            return Ok(documents);
        }

        [HttpGet("{id}")]
        public ActionResult<DocumentS> GetById(int id)
        {
            var document = _documentLogic.getDocumentById(id);
            if (document == null)
            {
                return NotFound();
            }
            return Ok(document);
        }

        [HttpPost]
        public IActionResult AddDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var allowedExtensions = new[] { ".pdf", ".docx", ".png", ".jpg", ".jpeg" };

            const long maxFileSize = 5 * 1024 * 1024; // 5 MB
            if (file.Length > maxFileSize)
            {
                return BadRequest("File size exceeds the 5MB limit.");
            }

            var originalFileName = Path.GetFileName(file.FileName);
            var safeOriginalName = Regex.Replace(originalFileName, @"[^a-zA-Z0-9_\.-]", "_");
            var fileExtension = Path.GetExtension(safeOriginalName).ToLowerInvariant();

            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest("File type not allowed. Allowed types: .pdf, .docx, .png, .jpg, .jpeg");
            }
            var storedFileName = Guid.NewGuid() + fileExtension;

            using var memoryStream = new MemoryStream();
            file.CopyTo(memoryStream);

            var document = new DocumentS
            {
                FileName = safeOriginalName,
                //StoredfileName = storedFileName,
                ContentType = file.ContentType,
                FileSize = file.Length,
                CreatedAt = DateTime.Now,
                Data = memoryStream.ToArray()
            };

            _documentLogic.addDocument(document);

            //return CreatedAtAction(nameof(GetById), new { id = document.DocumentId }, document);
            return Ok(document.DocumentId);
        }



        [HttpDelete("{id}")]
        public IActionResult DeleteDocument(int id)
        {
            _documentLogic.deleteDocument(id);
            _hubContext.Clients.All.SendAsync("UpdateDocument");
            return NoContent();
        }

        [HttpPost("{documentid}/houses/{houseid}")]
        public void addDocumentToHouse(int houseid, int documentid)
        {
            _documentLogic.addHouseToDocument(houseid, documentid);
            _hubContext.Clients.All.SendAsync("DocumentAddedToHouse", houseid, documentid);
        }

        [HttpPost("{documentid}/flats/{flatid}")]
        public void addDocumentToFlat(int flatid, int documentid)
        {
            _documentLogic.addDocumentToFlat(flatid, documentid);
            _hubContext.Clients.All.SendAsync("DocumentAddedToFlat", flatid, documentid);
        }

        [HttpGet("{houseId}/documents")]
        public IList<DocumentS> GetDocumentsByHouseId(int houseId)
        {
            return _documentLogic.getHousesByDocumentId(houseId);
        }

        [HttpGet("documents-with-houses")]
        public ActionResult<List<HouseDocumentsFlatsDTO>> GetDocumentsWithHouses()
        {
            var result = _documentLogic.GetDocumentsWithHousesAndFlatsAsync();
            return Ok(result);
        }
        [HttpGet("{houseid}/documents-flats-houses")]
        public ActionResult<List<HouseDocumentsFlatsDTO>> GetDocumentsFlatsHousesByHouseId(int houseid)
        {
            var result = _documentLogic.GetDocumentsFlatsHousesByHouseId(houseid);
            return Ok(result);
        }
    }
}

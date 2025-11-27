using System.Diagnostics;
using System.Threading.Tasks;
using AWS_S3_FileuploadAndFilePreview.Models;
using AWS_S3_FileuploadAndFilePreview.Services;
using Microsoft.AspNetCore.Mvc;

namespace AWS_S3_FileuploadAndFilePreview.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IFileUploadService _fileUploadService;

        public HomeController(ILogger<HomeController> logger,IFileUploadService fileUploadService)
        {
            _logger = logger;
            _fileUploadService = fileUploadService;
        }

        public async Task<IActionResult> Index()
        {
            var files = await this._fileUploadService.GetFileListAsync();
            ViewBag.Files = files.S3Objects;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async ValueTask<IActionResult> Details(Guid id)
        {
            var objrepondse = await _fileUploadService.GetFileAsync(id);

            var file=File(objrepondse.ResponseStream, objrepondse.Headers.ContentType);

            return file;
        } 

        [HttpPost]
        public async Task<IActionResult> FileUpload(IFormFile formFile)
        {
            if (formFile == null)
            {
                return RedirectToAction("Index");
            }
            var id = Guid.NewGuid();
            await _fileUploadService.UploadFileAsync(id,formFile);


            return RedirectToAction("Index");
        }
    }
}

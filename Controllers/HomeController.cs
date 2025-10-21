using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using VideoCatalogue.Models;

namespace VideoCatalogue.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public HomeController(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _configuration = configuration;
        }

        public HttpResponse GetResponse()
        {
            return Response;
        }

        public IActionResult Index(bool? uploadSuccess = null, string uploadError = null)
        {
            var model = new HomeIndexViewModel
            {
                VideoFiles = GetVideoCatalog(),
                UploadSuccess = uploadSuccess,
                UploadError = uploadError
            };

            // Determine the active view based on the result of a recent upload
            model.ActiveView = uploadSuccess == true
                ? "Catalogue"
                : (uploadError != null || uploadSuccess == false ? "UploadForm" : "Catalogue");

            return View(model);
        }

        [HttpGet]
        public IActionResult LoadPartial(string viewName)
        {
            switch (viewName)
            {
                case "Catalogue":
                    var model = new HomeIndexViewModel { VideoFiles = GetVideoCatalog() };
                    return PartialView("_VideoCataloguePartial", model);
                case "UploadForm":
                    return PartialView("_UploadFormPartial");
                default:
                    return NotFound();
            }
        }

        private List<VideoFileViewModel> GetVideoCatalog()
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var mediaFolder = _configuration["MediaFolder"].ToString();
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            var mediaPath = Path.Combine(_env.ContentRootPath, mediaFolder);

            var files = Directory.GetFiles(mediaPath, "*.mp4")
                             .OrderBy(f => new FileInfo(f).Name)
                             .ToList();

            var catalog = new List<VideoFileViewModel>();

            foreach (var filePath in files)
            {
                var fileInfo = new FileInfo(filePath);
                catalog.Add(new VideoFileViewModel
                {
                    FileName = fileInfo.Name,
                    FileSizeKB = fileInfo.Length / 1024,
                    Url = $"/{mediaFolder}/{fileInfo.Name}"
                });
            }

            return catalog;
        }
    }
}
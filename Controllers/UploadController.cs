using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace VideoCatalogue.Controllers
{
    // Set the file upload limit to 200MB (200 * 1024 * 1024 bytes)
    [RequestSizeLimit(209715200)]
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private const string MediaFolderName = "Media";

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] IEnumerable<IFormFile> files)
        {
            var mediaPath = Path.Combine(_env.ContentRootPath, MediaFolderName);

            if (files == null || !files.Any())
            {
                return BadRequest("No files selected for upload.");
            }

            foreach (var file in files)
            {
                // Only allow MP4 files
                if (!file.FileName.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest($"File '{file.FileName}' is not an MP4 file and cannot be uploaded.");
                }

                try
                {
                    var filePath = Path.Combine(mediaPath, file.FileName);
                    // Overwrite pre-existing file
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
                catch (FileNotFoundException ex)
                {
                    // Internal server error during file processing
                    return StatusCode((int)HttpStatusCode.NotFound,
                        $"Selected file {file.FileName} does not exist: {ex.Message}");
                }
                catch (Exception ex)
                {
                    // Internal server error during file processing
                    return StatusCode((int)HttpStatusCode.InternalServerError,
                        $"An error occurred during upload of file {file.FileName}: {ex.Message}");
                }
            }

            return Ok(new { message = "Upload successful" });
        }
    }
}
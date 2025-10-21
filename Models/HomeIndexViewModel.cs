using VideoCatalogue.Models;

namespace VideoCatalogue.Controllers
{
    public class HomeIndexViewModel
    {
        public List<VideoFileViewModel> VideoFiles { get; set; } = new List<VideoFileViewModel>();
        public bool? UploadSuccess { get; set; }
        public string? UploadError { get; set; }
        public string ActiveView { get; set; } = "Catalogue";
    }
}
namespace VideoCatalogue.Models
{
    public class VideoFileViewModel
    {
        public string FileName { get; set; } = string.Empty;
        public long FileSizeKB { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
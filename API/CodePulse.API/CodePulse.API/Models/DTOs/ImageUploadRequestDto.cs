namespace CodePulse.API.Models.DTOs
{
    public class ImageUploadRequestDto
    {
        public IFormFile File { get; set; }

        public string FileName { get; set; }

        public string Title { get; set; }
    }
}

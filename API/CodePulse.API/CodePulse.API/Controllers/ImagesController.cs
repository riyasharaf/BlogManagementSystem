using CodePulse.API.Models.Domains;
using CodePulse.API.Models.DTOs;
using CodePulse.API.Repository.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepo imageRepo;

        public ImagesController(IImageRepo imageRepo)
        {
            this.imageRepo = imageRepo;
        }

        //POST : {apibaseurl}/api/images
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadImage([FromForm] ImageUploadRequestDto request)
        {
            ValidateFileUpload(request.File);

            if (ModelState.IsValid)
            {
                // File Upload
                var blogImage = new BlogImage
                {
                    FileExtension = Path.GetExtension(request.File.FileName).ToLower(),
                    FileName = request.FileName,
                    Title = request.Title,
                    DateCreated = DateTime.Now,
                };

                blogImage = await imageRepo.Upload(request.File, blogImage);

                // Domain to DTO
                var response = new BlogImageDTO
                {
                    Id = blogImage.Id,
                    FileExtension = blogImage.FileExtension,
                    Title = blogImage.Title,
                    DateCreated = blogImage.DateCreated,
                    FileName = blogImage.FileName,
                    Url = blogImage.Url,
                };

                return Ok(response);
            }

            return BadRequest(ModelState);
        }

        private void ValidateFileUpload(IFormFile file)
        {
            var allowedExtensions = new string[] { ".jpg", ".jpeg", ".png" };

            if (!allowedExtensions.Contains(Path.GetExtension(file.FileName).ToLower()))
            {
                ModelState.AddModelError("file", "Unsupported file format");
            }

            if (file.Length > 10485768)
            {
                ModelState.AddModelError("file", "File size cannot be more than 10MB");
            }
        }


        //GET : /api/Images
        [HttpGet]
        public async Task<IActionResult> GetAllImages()
        {
            //call image repository to get all images 
            var images = await imageRepo.GetAll();

            //domain model to dto model
            var response = new List<BlogImageDTO>();
            foreach( var image in images)
            {
                response.Add(new BlogImageDTO
                {
                    Id = image.Id,
                    FileExtension = image.FileExtension,
                    Title = image.Title,
                    DateCreated = image.DateCreated,
                    FileName = image.FileName,
                    Url = image.Url,
                });
            }

            return Ok(response);
        }
    
    }
}

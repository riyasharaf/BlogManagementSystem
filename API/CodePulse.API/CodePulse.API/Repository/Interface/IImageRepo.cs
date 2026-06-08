using CodePulse.API.Models.Domains;
using System.Net;

namespace CodePulse.API.Repository.Interface
{
    public interface IImageRepo
    {

        Task<BlogImage> Upload(IFormFile file, BlogImage blogImage);

        Task<IEnumerable<BlogImage>> GetAll();
    }
}

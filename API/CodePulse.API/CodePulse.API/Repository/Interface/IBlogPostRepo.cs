using CodePulse.API.Models.Domains;

namespace CodePulse.API.Repository.Interface
{
    public interface IBlogPostRepo
    {
         Task<BlogPost> CreateAsync(BlogPost blogPost);

         Task<IEnumerable<BlogPost>> GetAsync();
        Task<BlogPost?> GetByIdAsync(Guid id);

       Task<BlogPost?> UpdateAsync(BlogPost blogPost);

       Task<BlogPost?> DeleteAsync(Guid id);

        Task<BlogPost?> GetByUrlHandleAsync(string urlHandle);
    
    }
}

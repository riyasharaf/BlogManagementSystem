using CodePulse.API.Data;
using CodePulse.API.Models.Domains;
using CodePulse.API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Repository.Implementation
{
    public class BlogPostRepo : IBlogPostRepo
    {
        private readonly ApplicationDBContext dBContext;

        public BlogPostRepo(ApplicationDBContext dBContext)
        { 
            this.dBContext = dBContext;
            
        }
        public async Task<BlogPost> CreateAsync(BlogPost blogPost)
        {
          await dBContext.BlogPosts.AddAsync(blogPost);
          await dBContext.SaveChangesAsync();
          return blogPost; 
        }

        public async Task<BlogPost?> DeleteAsync(Guid id)
        {
           var existingBlogPost = await dBContext.BlogPosts.FirstOrDefaultAsync(x => x.Id == id);
           if(existingBlogPost != null)
            {
                dBContext.BlogPosts.Remove(existingBlogPost);

                await dBContext.SaveChangesAsync();
                return existingBlogPost;
            }
            return null;
        
        }

        public async Task<IEnumerable<BlogPost>> GetAsync()
        {
           return  await dBContext.BlogPosts.Include(x => x.Categories).ToListAsync();

        }

        public async Task<BlogPost?> GetByIdAsync(Guid id)
        {
           return await dBContext.BlogPosts.Include(x => x.Categories).FirstOrDefaultAsync(x => x.Id == id);

        }

        public async Task<BlogPost?> GetByUrlHandleAsync(string urlHandle)
        {
            return await dBContext.BlogPosts.Include(x => x.Categories).FirstOrDefaultAsync(x => x.UrlHandle == urlHandle);
        }

        public async Task<BlogPost?> UpdateAsync(BlogPost blogPost)
        {
          var existingBlogPost =  await dBContext.BlogPosts.Include(x => x.Categories).FirstOrDefaultAsync
                       (x => x.Id == blogPost.Id);

            if(existingBlogPost == null)
            {
                return null;
            }
            //update blogPost
            dBContext.Entry(existingBlogPost).CurrentValues.SetValues(blogPost);
            //update categories
            existingBlogPost.Categories = blogPost.Categories;
            await dBContext.SaveChangesAsync();

            return blogPost;
        
        }
    }
}

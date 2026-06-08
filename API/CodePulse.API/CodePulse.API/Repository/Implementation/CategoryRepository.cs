using CodePulse.API.Data;
using CodePulse.API.Models.Domains;
using CodePulse.API.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Repository.Implementation
{
    public class CategoryRepository : ICategoryInterface
    {
        private readonly ApplicationDBContext dBContext;

        public CategoryRepository(ApplicationDBContext dBContext)
        {
            this.dBContext = dBContext;
        }



        public async Task<Category> CreateAsync(Category category)
        {
            await dBContext.Categories.AddAsync(category);
            await dBContext.SaveChangesAsync();

            return category;
        }

        public async Task<Category?> DeleteAsync(Guid id)
        {
          var existingCategory=  await dBContext.Categories.FirstOrDefaultAsync(x => x.id == id);

            if(existingCategory is null)
            {
                return null;
            }
            dBContext.Categories.Remove(existingCategory);
            await dBContext.SaveChangesAsync();
            return existingCategory;

        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {

          return  await dBContext.Categories.ToListAsync();

        }

        public async Task<Category?> GetById(Guid id)
        {
           return await dBContext.Categories.FirstOrDefaultAsync(x => x.id == id);
        }

        public async Task<Category?> UpdateAsync(Category category)
        {
           var existingCategory =  await dBContext.Categories.FirstOrDefaultAsync(x => x.id == category.id);
           
            if(existingCategory != null)
            {
                dBContext.Entry(existingCategory).CurrentValues.SetValues(category);
                await dBContext.SaveChangesAsync();
                return category;
            
            }
            return null;
        
        }
    }
}

using CodePulse.API.Models.Domains;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace CodePulse.API.Repository.Interface
{
    public interface ICategoryInterface
    {
        //we dont use dtos in interfaces.. only domnain models allowed.

        Task<Category> CreateAsync(Category category);
        Task<IEnumerable<Category>> GetAllAsync();

       Task<Category?> GetById(Guid id);

        Task<Category?> UpdateAsync(Category category);

       Task <Category?> DeleteAsync(Guid id);
    }
}

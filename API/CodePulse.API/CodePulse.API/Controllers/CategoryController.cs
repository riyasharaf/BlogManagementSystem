using CodePulse.API.Data;
using CodePulse.API.Models.Domains;
using CodePulse.API.Models.DTOs;
using CodePulse.API.Repository.Implementation;
using CodePulse.API.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryInterface categoryInterface;

        public CategoryController(ICategoryInterface categoryInterface)
        {
            this.categoryInterface = categoryInterface;
        }
        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequestDto request)
        {
            //map dto to domain model
            var category = new Category()
            {
                Name = request.Name,
                UrlHandle = request.UrlHandle
            };

            await categoryInterface.CreateAsync(category);

            //map domain to dto bcoz we never expose domain model directly in our application
            var response = new CategoryDto()
            {
                Name = category.Name,
                id = category.id,
                UrlHandle = category.UrlHandle
            };
            return Ok(response);

        }

        //GET : /api/Category
        [HttpGet]
     
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await categoryInterface.GetAllAsync();

            //map domain model to dto
            var response = new List<CategoryDto>();
            foreach (var category in categories)
            {
                response.Add(new CategoryDto
                {
                    id = category.id,
                    Name = category.Name,
                    UrlHandle = category.UrlHandle
                });
            }

            return Ok(response);
        }
    


    //Get Single Category by id. : /api/Category/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetCategoryById([FromRoute]Guid id)
        {
            var existingcategory = await categoryInterface.GetById(id);

            if (existingcategory == null) 
            {

                return NotFound();
            }

            var response = new CategoryDto{
                id = existingcategory.id,
                Name = existingcategory.Name,
                UrlHandle = existingcategory.UrlHandle,
            };

            return Ok(response);
        }

        //Put Method : /api/Category/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> EditCategory([FromRoute] Guid id , UpdateCategoryDto request)
        {
            //dto to domain

            var category = new Category
            {
                id = id,
                Name = request.Name,
                UrlHandle = request.UrlHandle,
            };

           category =  await categoryInterface.UpdateAsync(category);

            if(category == null)
            {
                return NotFound();
            }

            //domain to dto
            var response = new CategoryDto
            {
                id = category.id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };

            return Ok(response);



        }


        //Delete : /api/Category/{id}

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        {
           var category = await categoryInterface.DeleteAsync(id);
            if (category is null)
            {
                return NotFound();
            }

            //domain to dto
            var response = new CategoryDto
            {
                id = category.id,
                Name = category.Name,
                UrlHandle = category.UrlHandle
            };

            return Ok(response);

        }


    }
}

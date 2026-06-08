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
    public class BlogPostController : ControllerBase
    {
       
        private readonly IBlogPostRepo blogPostrepo;
        private readonly ICategoryInterface categoryInterface;

        public BlogPostController(IBlogPostRepo blogPostrepo ,ICategoryInterface categoryInterface)
        {
            this.blogPostrepo = blogPostrepo;
            this.categoryInterface = categoryInterface;
        }



        [HttpPost]
        [Authorize(Roles = "Writer")]

        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostRequestDto request)
        {
            //Convert Dto to model
            var blogpost = new BlogPost
            {
                Author = request.Author,
                Title = request.Title,
                Content = request.Content,
                FeaturedImageUrl = request.FeaturedImageUrl,
                IsVisible = request.IsVisible,
                ShortDescription = request.ShortDescription,
                UrlHandle = request.UrlHandle,
                PublishedDate = request.PublishedDate,
                Categories = new List<Category>()


            };


            foreach(var categoryGuid in request.Categories)
            {
                var existingCategory = await  categoryInterface.GetById(categoryGuid);
                if (existingCategory != null)
                {
                    blogpost.Categories.Add(existingCategory);
                }
            }


            blogpost = await blogPostrepo.CreateAsync(blogpost);


            //convert domian model back to DTO
            var response = new BlogPostDto
            {
                Author = blogpost.Author,
                Title = blogpost.Title,
                Content = blogpost.Content,
                FeaturedImageUrl = blogpost.FeaturedImageUrl,
                IsVisible = blogpost.IsVisible,
                ShortDescription = blogpost.ShortDescription,
                UrlHandle = blogpost.UrlHandle,
                PublishedDate = blogpost.PublishedDate,
                Categories = blogpost.Categories.Select(x => new CategoryDto
                {
                    id = x.id,
                    Name=x.Name,
                    UrlHandle=x.UrlHandle,

                }).ToList()
            };

            return Ok(response);

        }
        //GET : {apibaseurl}/api/blogposts
        [HttpGet]
        public async Task<IActionResult> GetAllBlogPosts()
        {
            var blogPosts = await blogPostrepo.GetAsync();
             

            //Convert domian to dto

            var response = new List<BlogPostDto>();
            foreach (var blogpost in blogPosts)
            {
                response.Add(new BlogPostDto
                {
                    Id = blogpost.Id,
                    Author = blogpost.Author,
                    Title = blogpost.Title,
                    Content = blogpost.Content,
                    FeaturedImageUrl = blogpost.FeaturedImageUrl,
                    IsVisible = blogpost.IsVisible,
                    ShortDescription = blogpost.ShortDescription,
                    UrlHandle = blogpost.UrlHandle,
                    PublishedDate = blogpost.PublishedDate,
                    Categories = blogpost.Categories.Select(x => new CategoryDto
                    {
                        id = x.id,
                        Name = x.Name,
                        UrlHandle = x.UrlHandle,

                    }).ToList()
                });


            }
            return Ok(response);
        }


        //Get: by urlhandle

        [HttpGet]
        [Route("{urlHandle}")]

        public async Task<IActionResult> GetBlogPostByUrlHandle([FromRoute] string urlHandle)
        {
            //get blogpost detailsby repo
            var blogpost = await blogPostrepo.GetByUrlHandleAsync(urlHandle);
      
            //domain to dto

            if(blogpost is null)
            {
                return NotFound();
            }
            var response = new BlogPostDto
            {
                Author = blogpost.Author,
                Title = blogpost.Title,
                Content = blogpost.Content,
                FeaturedImageUrl = blogpost.FeaturedImageUrl,
                IsVisible = blogpost.IsVisible,
                ShortDescription = blogpost.ShortDescription,
                UrlHandle = blogpost.UrlHandle,
                PublishedDate = blogpost.PublishedDate,
                Categories = blogpost.Categories.Select(x => new CategoryDto
                {
                    id = x.id,
                    Name = x.Name,
                    UrlHandle = x.UrlHandle,

                }).ToList()
            };

            return Ok(response);
        }

        //get method by id

        [HttpGet]
        [Route("{id:guid}")]

        public async Task<IActionResult> GetBlogPostById([FromRoute] Guid id)
        {
              //Get the BlogPost from repo
           var blogpost =  await blogPostrepo.GetByIdAsync(id);
            if(blogpost is null)
            {
                return NotFound();
            }

            //domain to dto
         
            var response = new BlogPostDto
            {
                Id = blogpost.Id,
                Author = blogpost.Author,
                Title = blogpost.Title,
                Content = blogpost.Content,
                FeaturedImageUrl = blogpost.FeaturedImageUrl,
                IsVisible = blogpost.IsVisible,
                ShortDescription = blogpost.ShortDescription,
                UrlHandle = blogpost.UrlHandle,
                PublishedDate = blogpost.PublishedDate,
                Categories = blogpost.Categories.Select(x => new CategoryDto
                {
                    id = x.id,
                    Name = x.Name,
                    UrlHandle = x.UrlHandle,

                }).ToList()
            };

            return Ok(response);


        }

        //put 
        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateBlogById([FromRoute] Guid id ,UpdateBlogPostRequest request)
        {
            //convert DTO to Domain Model
            var blogPost = new BlogPost
            {
                Id = id,
                Author = request.Author,
                Title = request.Title,
                Content = request.Content,
                FeaturedImageUrl = request.FeaturedImageUrl,
                IsVisible = request.IsVisible,
                ShortDescription = request.ShortDescription,
                UrlHandle = request.UrlHandle,
                PublishedDate = request.PublishedDate,
                Categories = new List<Category>()

            };

            //foreach loop
            foreach(var categoryGuid in request.Categories)
            {
             var existingCategory = await categoryInterface.GetById(categoryGuid);
             if(existingCategory != null)
                {
                    blogPost.Categories.Add(existingCategory);
                }
            
            }

            // Call Repository to update blogpost domain method

          var updatedBlogPost =    await blogPostrepo.UpdateAsync(blogPost);
             if(updatedBlogPost == null)
            {
                return NotFound();
            }

             var response = new BlogPostDto
             {
                 Author = blogPost.Author,
                 Title = blogPost.Title,
                 Content = blogPost.Content,
                 FeaturedImageUrl = blogPost.FeaturedImageUrl,
                 IsVisible = blogPost.IsVisible,
                 ShortDescription = blogPost.ShortDescription,
                 UrlHandle = blogPost.UrlHandle,
                 PublishedDate = blogPost.PublishedDate,
                 Categories = blogPost.Categories.Select(x => new CategoryDto
                 {
                     id = x.id,
                     Name = x.Name,
                     UrlHandle = x.UrlHandle,

                 }).ToList()
             };

            return Ok(response);

        }
      
       //DELETE
       [HttpDelete]
       [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteBlogPost([FromRoute]Guid id)
        {
          var deletedBlogPost =  await blogPostrepo.DeleteAsync(id);
          if(deletedBlogPost == null) { return NotFound(); }

            var response = new BlogPostDto
            {
                Id = deletedBlogPost.Id,
                Author = deletedBlogPost.Author,
                Title = deletedBlogPost.Title,
                Content = deletedBlogPost.Content,
                FeaturedImageUrl = deletedBlogPost.FeaturedImageUrl,
                IsVisible = deletedBlogPost.IsVisible,
                ShortDescription = deletedBlogPost.ShortDescription,
                UrlHandle = deletedBlogPost.UrlHandle,
                PublishedDate = deletedBlogPost.PublishedDate,
            };

            return Ok(response);    
        }



    }
    }







using CodePulse.API.Models.DTOs;
using CodePulse.API.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userMManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userMManager , ITokenRepository tokenRepository)
        {
            this.userMManager = userMManager;
            this.tokenRepository = tokenRepository;
        }

       

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var identityUser = await userMManager.FindByEmailAsync(request.Email);

            // Check Email
            if (identityUser is not null)
            {
                // Check Password
                var checkPassword = await userMManager.CheckPasswordAsync(identityUser, request.Password);

                if (checkPassword)
                {
                    var roles = await userMManager.GetRolesAsync(identityUser);


                   var jwtToken =  tokenRepository.CreateJwtToken(identityUser, roles.ToList());


                    var response = new LoginResponsedto()
                    {
                        Email = request.Email,
                        Roles = roles.ToList(),
                      
                    };

                    Response.Cookies.Append("access_token", jwtToken, new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = false,
                        SameSite = SameSiteMode.Lax,
                        Expires = DateTime.UtcNow.AddMinutes(15)
                    });

                    // Return response
                    return Ok(response);
                }
            }

            ModelState.AddModelError("", "Email or Password Incorrect");

            return ValidationProblem(ModelState);
        }

        //Post
        [HttpPost]
        [Route("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            // Create Identity User Object
            var user = new IdentityUser
            {
                UserName = request.Email?.Trim(),
                Email = request.Email?.Trim()
            };

            // Create User
            var identityResult = await userMManager.CreateAsync(user, request.Password);

            if (identityResult.Succeeded)
            {
                // Add role to user (Reader)
                identityResult = await userMManager.AddToRoleAsync(user, "Reader");

                if (identityResult.Succeeded)
                {
                    return Ok("User was registered! Please login.");
                }
            }

            // If any error occurs
            if (identityResult.Errors.Any())
            {
                foreach (var error in identityResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return ValidationProblem(ModelState);
        }


        //Get : {apiBaseUrl}/api/auth/me
        [Authorize]
        [HttpGet]
        [Route("me")]
        public IActionResult UserDetails()
        {
            if(User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return Unauthorized();
            }

            var response = new LoginResponsedto
            {
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                Roles = User.FindAll(ClaimTypes.Role).Select(x => x.Value).ToList()
            };

            return Ok(response);
        }


        [HttpPost]
        [Route("Logout")]
        public IActionResult LogOut()
        {

            //override the previous cookie

            Response.Cookies.Append("access_token", "", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(-1)

            });
            return Ok();
        }
    }
}
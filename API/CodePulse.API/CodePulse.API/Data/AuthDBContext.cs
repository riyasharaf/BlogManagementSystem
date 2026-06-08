using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    public class AuthDBContext : IdentityDbContext
    {
        public AuthDBContext(DbContextOptions<AuthDBContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var readerRoleid = "7a7bc137-6829-4e34-b5c3-8256579423eb";
            var writerRoleid = "f7ea701d-cf03-43f0-bf78-7bf04aaab1dc";
            //create reader and writer rolr

            var roles = new List<IdentityRole>
            {

               new IdentityRole()
               {
                   Id = readerRoleid,
                   Name = "Reader",
                   NormalizedName = "Reader".ToUpper(),
                   ConcurrencyStamp = readerRoleid,

               },
               new IdentityRole()
               {
                   Id = writerRoleid,
                   Name = "Writer",
                   NormalizedName = "Writer".ToUpper(),
                   ConcurrencyStamp = writerRoleid
               }
            };

            //seed the roles

            builder.Entity<IdentityRole>().HasData(roles);

            //Create an admin user
            var adminUserId = "b77c3c43-4485-48bd-8404-41da3ce70b10";
            var admin = new IdentityUser()
            {
                Id = adminUserId,
                UserName = "admin@codepulse.com",
                Email = "admin@codepulse.com",
                NormalizedEmail = "admin@codepulse.com".ToUpper(),
                NormalizedUserName = "admin@codepulse.com".ToUpper()
            };

            admin.PasswordHash = new PasswordHasher<IdentityUser>().HashPassword(admin, "Admin@123");
            builder.Entity<IdentityUser>().HasData(admin);

            //Give roles to admin
            var adminRoles = new List<IdentityUserRole<string>>()
            {
                new()
                {
                    UserId = adminUserId,
                    RoleId = readerRoleid
                },

                new()
                {
                    UserId = adminUserId,
                    RoleId = writerRoleid
                }
            };

            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);


        }

        
    }
}

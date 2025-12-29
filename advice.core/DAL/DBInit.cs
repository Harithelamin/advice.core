using advice.core.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace advice.core.DAL
{
    public static class DBInit
    {
        public static async Task InitializeAsync(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<SystemContekst>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Apply migrations
            //await db.Database.MigrateAsync();

            // for InMemory database
            await db.Database.EnsureCreatedAsync();

            // ---------- Create Roles ----------
            //string[] roles = { "Admin", "User" };
            string[] roles = { "admin", "user" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // ---------- Create Admin ----------
            const string adminUsername = "admin";
            var adminUser = await userManager.FindByNameAsync(adminUsername);

            if (adminUser == null)
            {
                adminUser = new User
                {
                    UserName = adminUsername,
                    Email = "test@yahoo.com",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@12345");
                if (!result.Succeeded)
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(adminUser, "admin");
            }

            // ---------- Create Normal User ----------
            const string userUsername = "hassan";
            var normalUser = await userManager.FindByNameAsync(userUsername);

            if (normalUser == null)
            {
                normalUser = new User
                {
                    UserName = userUsername,
                    Email = "user@shoot.com",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(normalUser, "User@12345");
                if (!result.Succeeded)
                    throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(normalUser, "user");
            }
        }
    }
}

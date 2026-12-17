using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Srmp.Api.Authorization.Enums;
using Srmp.Api.Configurations;
using Srmp.Api.Entities;

namespace Srmp.Api.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<User>>();
            var seedAdmin = serviceProvider.GetRequiredService<IOptions<SeedAdminSettings>>().Value;

            foreach (var roleName in Enum.GetNames<AppRole>())
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            if (string.IsNullOrWhiteSpace(seedAdmin.Email) || string.IsNullOrWhiteSpace(seedAdmin.Password))
            {
                return;
            }

            var existingAdmin = await userManager.FindByEmailAsync(seedAdmin.Email);
            if (existingAdmin is null)
            {
                var admin = new User
                {
                    UserName = seedAdmin.Email,
                    Email = seedAdmin.Email,
                    FirstName = seedAdmin.FirstName,
                    LastName = seedAdmin.LastName,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, seedAdmin.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(" ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Could not create the seed administrator. {errors}");
                }

                await userManager.AddToRoleAsync(admin, nameof(AppRole.Administrator));
            }
        }
    }
}

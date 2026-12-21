using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Identity;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var configuration = services.GetRequiredService<IConfiguration>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var email = configuration["Admin:Email"];
        var password = configuration["Admin:Password"];

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || await userManager.FindByEmailAsync(email) != null)
            return;

        var admin = new AppUser { FirstName = "System", LastName = "Admin", UserName = "admin", Email = email, Role = UserRole.Admin };
        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Admin was not created: " + string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}

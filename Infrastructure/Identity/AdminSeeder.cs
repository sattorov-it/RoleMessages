using Application.Common;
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
        var phone = PhoneHelper.OnlyDigits(configuration["Admin:Phone"]);
        var password = configuration["Admin:Password"];

        if (!PhoneHelper.IsValid(phone) || string.IsNullOrEmpty(password) || await userManager.FindByNameAsync(phone) != null)
            return;

        // Админ, созданный раньше для входа по email: даём ему номер телефона
        var oldAdmin = await userManager.FindByNameAsync("admin");
        if (oldAdmin != null && oldAdmin.Role == UserRole.Admin)
        {
            oldAdmin.UserName = phone;
            oldAdmin.PhoneNumber = phone;
            Check(await userManager.UpdateAsync(oldAdmin));
            return;
        }

        var admin = new AppUser { FirstName = "System", LastName = "Admin", UserName = phone, PhoneNumber = phone, Role = UserRole.Admin };
        Check(await userManager.CreateAsync(admin, password));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException("Admin was not saved: " + string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}

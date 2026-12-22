using Application.Common;
using Domain.Entities;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Identity;

// Тестовые пользователи по одному на роль. Запускается только в режиме Development.
public static class DemoUsersSeeder
{
    public const string Password = "Test123!";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<AppUser>>();

        var demo = new[]
        {
            ("992900000001", "Саидов", "Фарух", UserRole.Director),
            ("992900000002", "Алиев", "Хайриддин", UserRole.Manager),
            ("992900000003", "Иброхимов", "Рустам", UserRole.Employee),
            ("992900000004", "Мирзоев", "Бахром", UserRole.Employee),
        };

        foreach (var (phone, lastName, firstName, role) in demo)
        {
            if (await userManager.FindByNameAsync(phone) != null)
                continue;

            var user = new AppUser { FirstName = firstName, LastName = lastName, UserName = phone, PhoneNumber = phone, Role = role };
            await userManager.CreateAsync(user, Password);
        }
    }
}

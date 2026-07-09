using Microsoft.AspNetCore.Identity;
using BookstoreCatalog.Mvc.Models;

namespace BookstoreCatalog.Mvc.Data;

public static class DbInitializer
{
    public static async Task SeedIdentityAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = { "Admin", "Staff", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await CreateUserIfNotExists(userManager, "admin@bookstore.test", "Admin@123", "Admin", "Quản trị viên");
        await CreateUserIfNotExists(userManager, "staff@bookstore.test", "Staff@123", "Staff", "Nhân viên bán hàng");
        await CreateUserIfNotExists(userManager, "user@bookstore.test", "User@123", "User", "Khách hàng");
    }

    private static async Task CreateUserIfNotExists(
        UserManager<ApplicationUser> userManager,
        string email, string password, string role, string fullName)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }
}

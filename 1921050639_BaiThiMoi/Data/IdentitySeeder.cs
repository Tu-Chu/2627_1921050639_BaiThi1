using _1921050639_BaiThiMoi.Models;
using Microsoft.AspNetCore.Identity;

namespace _1921050639_BaiThiMoi.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = ["Admin", "Staff", "Student"];

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(new IdentityRole<int>(role));
                EnsureSucceeded(roleResult, $"Không thể tạo role {role}");
            }
        }

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };
            var userResult = await userManager.CreateAsync(admin, password);
            EnsureSucceeded(userResult, "Không thể tạo tài khoản Admin");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var assignment = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSucceeded(assignment, "Không thể gán role Admin");
        }
    }

    private static void EnsureSucceeded(IdentityResult result, string message)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"{message}: {string.Join(", ", result.Errors.Select(error => error.Description))}");
        }
    }
}
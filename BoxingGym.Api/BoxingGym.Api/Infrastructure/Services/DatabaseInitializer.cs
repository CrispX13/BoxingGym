using BoxingGym.Api.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BoxingGym.Api.Infrastructure.Services;

public class DatabaseInitializer
{
    private readonly AppDbContext _db;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public DatabaseInitializer(
        AppDbContext db,
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task InitializeAsync()
    {
        await _db.Database.MigrateAsync();

        // Роли
        var roles = new[] { "Admin", "Trainer", "Client" };

        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Админ по умолчанию
        var adminEmail = "admin@boxing-gym.local";
        var adminUser = await _userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(adminUser, "Admin123!");

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Типы абонементов как раньше
        if (!await _db.MembershipTypes.AnyAsync())
        {
            _db.MembershipTypes.AddRange(
                new MembershipType
                {
                    Name = "12 тренировок",
                    Price = 4500m,
                    MonthlyVisitLimit = 12
                },
                new MembershipType
                {
                    Name = "Безлимит",
                    Price = 5500m,
                    MonthlyVisitLimit = null
                }
            );

            await _db.SaveChangesAsync();
        }
    }
}

using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Persistence.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync())
            return;

        var organization = new Organization
        {
            Name = "HelpDesk Demo"
        };

        context.Organizations.Add(organization);

        await context.SaveChangesAsync();

        var admin = new User
        {
            FullName = "Administrador",
            Email = "admin@helpdesk.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"),
            Role = UserRole.Admin,
            OrganizationId = organization.Id
        };

        context.Users.Add(admin);

        await context.SaveChangesAsync();
    }
}
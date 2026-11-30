using HealthcareClaims.Domain.Constants;
using HealthcareClaims.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthcareClaims.Infrastructure.Data;

public static class DevelopmentUserSeeder
{
    public static async Task SeedAsync(
        ClaimsDbContext context,
        CancellationToken cancellationToken = default)
    {
        if (await context.Users.AnyAsync(cancellationToken))
            return;

        var users = new List<AppUser>
        {
            CreateUser(
                "admin",
                "admin@example.test",
                "AdminDemo123!",
                AppRoles.Admin),

            CreateUser(
                "provider",
                "provider@example.test",
                "ProviderDemo123!",
                AppRoles.Provider),

            CreateUser(
                "reviewer",
                "reviewer@example.test",
                "ReviewerDemo123!",
                AppRoles.ClaimsReviewer)
        };

        await context.Users.AddRangeAsync(
            users,
            cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }

    private static AppUser CreateUser(
        string username,
        string email,
        string password,
        string role)
    {
        return new AppUser
        {
            Id = Guid.NewGuid(),
            Username = username,
            Email = email,
            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(password),
            Role = role,
            IsActive = true
        };
    }
}
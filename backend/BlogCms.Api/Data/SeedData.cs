using BlogCms.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Api.Data;

public static class SeedData
{
    public static async Task EnsureSeededAsync(BlogDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Name = "Admin" },
                new Role { Name = "Blogger" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            db.Categories.Add(new Category { Name = "General", Slug = "general" });
            await db.SaveChangesAsync();
        }

        if (!await db.Users.AnyAsync())
        {
            var admin = new User
            {
                Email = "admin@example.com",
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
            };
            db.Users.Add(admin);
            await db.SaveChangesAsync();

            var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");
            db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = adminRole.Id });
            await db.SaveChangesAsync();
        }
    }
}



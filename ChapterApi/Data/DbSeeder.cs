using ChapterApi.Models;
using ChapterApi.Services;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ChapterContext db, IConfiguration config)
    {
        var senha = config["Seed:AdminSenha"];
        if (string.IsNullOrWhiteSpace(senha)) return;

        var email = (config["Seed:AdminEmail"] ?? "admin@chapter.com").Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(u => u.Email == email)) return;

        db.Usuarios.Add(new Usuario
        {
            Email = email,
            SenhaHash = PasswordHasher.Hash(senha),
            Perfil = Perfis.Admin
        });
        await db.SaveChangesAsync();
    }
}

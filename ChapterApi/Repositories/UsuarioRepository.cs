using ChapterApi.Data;
using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task AdicionarAsync(Usuario usuario);
}

public class UsuarioRepository(ChapterContext db) : IUsuarioRepository
{
    public Task<Usuario?> ObterPorEmailAsync(string email) =>
        db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public async Task AdicionarAsync(Usuario usuario)
    {
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
    }
}

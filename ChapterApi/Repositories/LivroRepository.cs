using ChapterApi.Data;
using ChapterApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ChapterApi.Repositories;

public interface ILivroRepository
{
    Task<List<Livro>> ListarAsync();
    Task<Livro?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Livro livro);
    Task SalvarAsync();
    Task RemoverAsync(Livro livro);
}

public class LivroRepository(ChapterContext db) : ILivroRepository
{
    public Task<List<Livro>> ListarAsync() =>
        db.Livros.AsNoTracking().OrderBy(l => l.Id).ToListAsync();

    public async Task<Livro?> ObterPorIdAsync(int id) => await db.Livros.FindAsync(id);

    public async Task AdicionarAsync(Livro livro)
    {
        db.Livros.Add(livro);
        await db.SaveChangesAsync();
    }

    public Task SalvarAsync() => db.SaveChangesAsync();

    public async Task RemoverAsync(Livro livro)
    {
        db.Livros.Remove(livro);
        await db.SaveChangesAsync();
    }
}

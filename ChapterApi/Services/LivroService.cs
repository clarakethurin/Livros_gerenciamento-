using ChapterApi.Dtos;
using ChapterApi.Exceptions;
using ChapterApi.Models;
using ChapterApi.Repositories;

namespace ChapterApi.Services;

public interface ILivroService
{
    Task<IEnumerable<LivroResponse>> ListarAsync();
    Task<LivroResponse> ObterAsync(int id);
    Task<LivroResponse> CadastrarAsync(LivroRequest request);
    Task AtualizarAsync(int id, LivroRequest request);
    Task RemoverAsync(int id);
}

public class LivroService(ILivroRepository repo) : ILivroService
{
    public async Task<IEnumerable<LivroResponse>> ListarAsync() =>
        (await repo.ListarAsync()).Select(Mapear);

    public async Task<LivroResponse> ObterAsync(int id) => Mapear(await BuscarAsync(id));

    public async Task<LivroResponse> CadastrarAsync(LivroRequest request)
    {
        var livro = new Livro
        {
            Titulo = request.Titulo.Trim(),
            QuantidadePaginas = request.QuantidadePaginas,
            Disponivel = request.Disponivel
        };
        await repo.AdicionarAsync(livro);
        return Mapear(livro);
    }

    public async Task AtualizarAsync(int id, LivroRequest request)
    {
        var livro = await BuscarAsync(id);
        livro.Titulo = request.Titulo.Trim();
        livro.QuantidadePaginas = request.QuantidadePaginas;
        livro.Disponivel = request.Disponivel;
        await repo.SalvarAsync();
    }

    public async Task RemoverAsync(int id) => await repo.RemoverAsync(await BuscarAsync(id));

    private async Task<Livro> BuscarAsync(int id) =>
        await repo.ObterPorIdAsync(id) ?? throw new NotFoundException($"Livro {id} não encontrado.");

    private static LivroResponse Mapear(Livro l) => new(l.Id, l.Titulo, l.QuantidadePaginas, l.Disponivel);
}

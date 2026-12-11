using ChapterApi.Dtos;
using ChapterApi.Exceptions;
using ChapterApi.Models;
using ChapterApi.Repositories;

namespace ChapterApi.Services;

public interface IAuthService
{
    Task<UsuarioResponse> RegistrarAsync(RegistroRequest request);
    Task<LoginResponse> LoginAsync(LoginRequest request);
}

public class AuthService(IUsuarioRepository repo, ITokenService tokens) : IAuthService
{
    public async Task<UsuarioResponse> RegistrarAsync(RegistroRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await repo.ObterPorEmailAsync(email) is not null)
            throw new ConflictException("Já existe um usuário com esse e-mail.");

       
        var usuario = new Usuario
        {
            Email = email,
            SenhaHash = PasswordHasher.Hash(request.Senha),
            Perfil = Perfis.Leitor
        };
        await repo.AdicionarAsync(usuario);
        return new UsuarioResponse(usuario.Id, usuario.Email, usuario.Perfil);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var usuario = await repo.ObterPorEmailAsync(email);

    
        if (usuario is null || !PasswordHasher.Verificar(request.Senha, usuario.SenhaHash))
            throw new UnauthorizedAppException("E-mail ou senha inválidos.");

        var (token, expira) = tokens.Gerar(usuario);
        return new LoginResponse(token, expira);
    }
}

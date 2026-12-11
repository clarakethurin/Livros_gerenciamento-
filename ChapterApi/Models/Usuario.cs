namespace ChapterApi.Models;

public static class Perfis
{
    public const string Admin = "Admin";
    public const string Leitor = "Leitor";
}

public class Usuario
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string Perfil { get; set; } = Perfis.Leitor;
}

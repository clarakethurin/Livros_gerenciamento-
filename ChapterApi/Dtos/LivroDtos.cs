using System.ComponentModel.DataAnnotations;

namespace ChapterApi.Dtos;

public class LivroRequest
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "O título deve ter entre 1 e 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;
   
    [Range(1, int.MaxValue, ErrorMessage = "A quantidade de páginas deve ser maior que zero.")]
    public int QuantidadePaginas { get; set; }

    public bool Disponivel { get; set; }
}

public record LivroResponse(int Id, string Titulo, int QuantidadePaginas, bool Disponivel);

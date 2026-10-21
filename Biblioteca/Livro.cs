using Biblioteca.Base;

namespace Biblioteca;

public class Livro : BaseEntity
{
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int AnoPublicacao { get; set; }
    public bool Disponivel { get; set; } = true;
    public Categoria Categoria { get; set; } = null!;
}

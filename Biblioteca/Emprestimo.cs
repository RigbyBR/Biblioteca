using Biblioteca.Base;

namespace Biblioteca;

public class Emprestimo : BaseEntity
{
    public Leitor Leitor { get; set; } = null!;
    public Livro Livro { get; set; } = null!;
    public DateTime DataEmprestimo { get; set; }
    public DateTime DataPrevistaDevolucao { get; set; }
    public DateTime? DataDevolucao { get; set; }
}
using System.ComponentModel;

namespace BibliotecaApp.Models
{
    // Só os campos que a tabela de livros precisa mostrar.
    public class LivroViewModel
    {
        public int Id { get; set; }

        [DisplayName("Título")]
        public string Titulo { get; set; } = string.Empty;

        public string Autor { get; set; } = string.Empty;

        public int Ano { get; set; }

        public string Categoria { get; set; } = string.Empty;

        [DisplayName("Situação")]
        public string Situacao { get; set; } = string.Empty;
    }

    // Só os campos que a tabela de empréstimos precisa mostrar.
    public class EmprestimoViewModel
    {
        public int Id { get; set; }

        public string Leitor { get; set; } = string.Empty;

        public string Livro { get; set; } = string.Empty;

        public string Retirada { get; set; } = string.Empty;

        [DisplayName("Devolver até")]
        public string DevolverAte { get; set; } = string.Empty;

        [DisplayName("Devolução")]
        public string Devolucao { get; set; } = string.Empty;

        [DisplayName("Situação")]
        public string Situacao { get; set; } = string.Empty;
    }
}
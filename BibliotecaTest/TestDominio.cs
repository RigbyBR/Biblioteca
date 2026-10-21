using Biblioteca;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace BibliotecaTest;

[TestClass]
public class TestDominio
{
    private static JsonSerializerOptions Opcoes()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    [TestMethod]
    public void TestCategoria()
    {
        var categoria = new Categoria { Id = 1, Nome = "Romance" };

        var json = JsonSerializer.Serialize(categoria, Opcoes());
        Console.WriteLine(json);

        Assert.IsNotNull(json);
        Assert.AreEqual("Romance", categoria.Nome);
    }

    [TestMethod]
    public void TestLivro()
    {
        var categoria = new Categoria { Id = 2, Nome = "Ficção Científica" };
        var livro = new Livro
        {
            Id = 1,
            Titulo = "Duna",
            Autor = "Frank Herbert",
            AnoPublicacao = 1965,
            Categoria = categoria
        };

        var json = JsonSerializer.Serialize(livro, Opcoes());
        Console.WriteLine(json);

        Assert.IsNotNull(json);
        Assert.IsTrue(livro.Disponivel);
        Assert.AreEqual("Ficção Científica", livro.Categoria.Nome);
    }

    [TestMethod]
    public void TestLeitor()
    {
        var leitor = new Leitor
        {
            Id = 1,
            Nome = "Maria Silva",
            Cpf = "12345678901",
            Email = "maria@email.com",
            Telefone = "18999999999"
        };

        var json = JsonSerializer.Serialize(leitor, Opcoes());
        Console.WriteLine(json);

        Assert.IsNotNull(json);
        Assert.AreEqual("Maria Silva", leitor.Nome);
    }

    [TestMethod]
    public void TestEmprestimo()
    {
        var categoria = new Categoria { Id = 3, Nome = "Aventura" };
        var livro = new Livro
        {
            Id = 2,
            Titulo = "O Hobbit",
            Autor = "J. R. R. Tolkien",
            AnoPublicacao = 1937,
            Categoria = categoria
        };
        var leitor = new Leitor
        {
            Id = 2,
            Nome = "João Souza",
            Cpf = "98765432100",
            Email = "joao@email.com",
            Telefone = "18988888888"
        };

        var hoje = DateTime.Now;
        var emprestimo = new Emprestimo
        {
            Id = 1,
            Leitor = leitor,
            Livro = livro,
            DataEmprestimo = hoje,
            DataPrevistaDevolucao = hoje.AddDays(7)
        };

        var json = JsonSerializer.Serialize(emprestimo, Opcoes());
        Console.WriteLine(json);

        Assert.IsNotNull(json);
        Assert.IsNull(emprestimo.DataDevolucao);
        Assert.IsTrue(emprestimo.DataPrevistaDevolucao > emprestimo.DataEmprestimo);
    }
}
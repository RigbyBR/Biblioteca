using Biblioteca;
using BibliotecaRepository.Base;
using BibliotecaRepository.Context;
using BibliotecaService.Base;
using BibliotecaService.Validators;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTest
{
    [TestClass]
    public class TestFluxoEmprestimo
    {
        // Cria os serviços em cima de um contexto (um "banco aberto").
        private static (BaseService<Categoria> categorias,
                        BaseService<Livro> livros,
                        BaseService<Leitor> leitores,
                        BaseService<Emprestimo> emprestimos) CriaServicos(BibliotecaContext contexto)
        {
            return (
                new BaseService<Categoria>(new BaseRepository<Categoria>(contexto)),
                new BaseService<Livro>(new BaseRepository<Livro>(contexto)),
                new BaseService<Leitor>(new BaseRepository<Leitor>(contexto)),
                new BaseService<Emprestimo>(new BaseRepository<Emprestimo>(contexto))
            );
        }

        [TestMethod]
        public void Emprestimo_DeveTirarOLivroDaListaDeDisponiveis_eDevolverNaDevolucao()
        {
            // Banco SQLite que vive só na memória: não precisa instalar nada.
            using var conexao = new SqliteConnection("DataSource=:memory:");
            conexao.Open();
            var opcoes = new DbContextOptionsBuilder<BibliotecaContext>().UseSqlite(conexao).Options;

            int livroId;
            int emprestimoId;

            // 1) Cadastra categoria, livro e leitor, e faz o empréstimo.
            using (var contexto = new BibliotecaContext(opcoes))
            {
                var (categorias, livros, leitores, emprestimos) = CriaServicos(contexto);

                var categoria = categorias.Create<CategoriaValidator>(new Categoria { Nome = "Romance" });
                var livro = livros.Create<LivroValidator>(new Livro
                {
                    Titulo = "Dom Casmurro",
                    Autor = "Machado de Assis",
                    AnoPublicacao = 1899,
                    Categoria = categoria
                });
                var leitor = leitores.Create<LeitorValidator>(new Leitor
                {
                    Nome = "Maria Silva",
                    Cpf = "12345678901",
                    Email = "maria@email.com",
                    Telefone = "18999999999"
                });

                // Mesmo jeito que a tela vai fazer:
                livro.Disponivel = false;
                var emprestimo = emprestimos.Create<EmprestimoValidator>(new Emprestimo
                {
                    Leitor = leitor,
                    Livro = livro,
                    DataEmprestimo = DateTime.Now,
                    DataPrevistaDevolucao = DateTime.Today.AddDays(7)
                });

                livroId = livro.Id;
                emprestimoId = emprestimo.Id;
            }

            // 2) Abre um contexto NOVO (como se o programa tivesse sido reaberto)
            //    e confere o que ficou gravado no banco.
            using (var contexto = new BibliotecaContext(opcoes))
            {
                var (_, livros, _, emprestimos) = CriaServicos(contexto);

                var livroNoBanco = livros.ReadById(livroId);
                Assert.IsNotNull(livroNoBanco);
                Assert.IsFalse(livroNoBanco.Disponivel, "O livro emprestado não pode estar disponível.");

                var disponiveis = livros.ReadAll(l => l.Disponivel);
                Assert.AreEqual(0, disponiveis.Count, "Nenhum livro deveria estar disponível.");

                // 3) Devolução: do mesmo jeito que a tela vai fazer.
                var emprestimo = emprestimos.ReadById(emprestimoId);
                Assert.IsNotNull(emprestimo);
                emprestimo.DataDevolucao = DateTime.Now;
                emprestimo.Livro.Disponivel = true;
                emprestimos.Update<EmprestimoValidator>(emprestimo);
            }

            // 4) Outro contexto novo: o livro deve ter voltado a ficar disponível.
            using (var contexto = new BibliotecaContext(opcoes))
            {
                var (_, livros, _, emprestimos) = CriaServicos(contexto);

                var livroNoBanco = livros.ReadById(livroId);
                Assert.IsNotNull(livroNoBanco);
                Assert.IsTrue(livroNoBanco.Disponivel, "Depois da devolução o livro deve estar disponível.");

                var emprestimo = emprestimos.ReadById(emprestimoId);
                Assert.IsNotNull(emprestimo);
                Assert.IsNotNull(emprestimo.DataDevolucao, "A data de devolução deve ter sido gravada.");
            }
        }

        [TestMethod]
        public void Validador_DeveRecusarCategoriaSemNome()
        {
            using var conexao = new SqliteConnection("DataSource=:memory:");
            conexao.Open();
            var opcoes = new DbContextOptionsBuilder<BibliotecaContext>().UseSqlite(conexao).Options;

            using var contexto = new BibliotecaContext(opcoes);
            var (categorias, _, _, _) = CriaServicos(contexto);

            var erro = Assert.ThrowsExactly<InvalidOperationException>(() =>
            {
                categorias.Create<CategoriaValidator>(new Categoria { Nome = "" });
            });

            StringAssert.Contains(erro.Message, "Nome da categoria deve ser informado");
        }
    }
}
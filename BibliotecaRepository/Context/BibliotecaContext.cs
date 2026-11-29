using Biblioteca;
using BibliotecaRepository.Mapping;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaRepository.Context
{
    public class BibliotecaContext : DbContext
    {
        public DbSet<Categoria> Categoria { get; set; } = null!;
        public DbSet<Livro> Livro { get; set; } = null!;
        public DbSet<Leitor> Leitor { get; set; } = null!;
        public DbSet<Emprestimo> Emprestimo { get; set; } = null!;

        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
        {
            // Cria o banco e as tabelas se ainda não existirem.
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoriaMap());
            modelBuilder.ApplyConfiguration(new LivroMap());
            modelBuilder.ApplyConfiguration(new LeitorMap());
            modelBuilder.ApplyConfiguration(new EmprestimoMap());
        }
    }
}

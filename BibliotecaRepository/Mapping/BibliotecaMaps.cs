using Biblioteca;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BibliotecaRepository.Mapping
{
    public class CategoriaMap : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.ToTable("Categoria");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(50);
        }
    }

    public class LivroMap : IEntityTypeConfiguration<Livro>
    {
        public void Configure(EntityTypeBuilder<Livro> builder)
        {
            builder.ToTable("Livro");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Titulo).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Autor).IsRequired().HasMaxLength(100);
            builder.Property(x => x.AnoPublicacao);
            builder.Property(x => x.Disponivel);
            builder.HasOne(x => x.Categoria)
                   .WithMany()
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

    public class LeitorMap : IEntityTypeConfiguration<Leitor>
    {
        public void Configure(EntityTypeBuilder<Leitor> builder)
        {
            builder.ToTable("Leitor");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Cpf).IsRequired().HasMaxLength(11);
            builder.Property(x => x.Email).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Telefone).IsRequired().HasMaxLength(11);
        }
    }

    public class EmprestimoMap : IEntityTypeConfiguration<Emprestimo>
    {
        public void Configure(EntityTypeBuilder<Emprestimo> builder)
        {
            builder.ToTable("Emprestimo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DataEmprestimo);
            builder.Property(x => x.DataPrevistaDevolucao);
            builder.Property(x => x.DataDevolucao);
            builder.HasOne(x => x.Leitor)
                   .WithMany()
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Livro)
                   .WithMany()
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
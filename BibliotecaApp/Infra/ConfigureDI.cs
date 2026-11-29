using Biblioteca;
using BibliotecaApp.Cadastros;
using BibliotecaRepository.Base;
using BibliotecaRepository.Context;
using BibliotecaService.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BibliotecaApp.Infra
{
    public static class ConfigureDI
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        public static void Configure()
        {
            var services = new ServiceCollection();

            // O banco é um arquivo "biblioteca.db" que fica ao lado do programa.
            var caminhoDoBanco = Path.Combine(AppContext.BaseDirectory, "biblioteca.db");
            services.AddDbContext<BibliotecaContext>(opcoes => opcoes.UseSqlite($"Data Source={caminhoDoBanco}"));

            // Repositórios (falam com o banco)
            services.AddScoped<IBaseRepository<Categoria>, BaseRepository<Categoria>>();
            services.AddScoped<IBaseRepository<Livro>, BaseRepository<Livro>>();
            services.AddScoped<IBaseRepository<Leitor>, BaseRepository<Leitor>>();
            services.AddScoped<IBaseRepository<Emprestimo>, BaseRepository<Emprestimo>>();

            // Serviços (validam e chamam o repositório)
            services.AddScoped<IBaseService<Categoria>, BaseService<Categoria>>();
            services.AddScoped<IBaseService<Livro>, BaseService<Livro>>();
            services.AddScoped<IBaseService<Leitor>, BaseService<Leitor>>();
            services.AddScoped<IBaseService<Emprestimo>, BaseService<Emprestimo>>();

            // Telas
            services.AddTransient<CadastroCategoria>();
            services.AddTransient<CadastroLivro>();
            services.AddTransient<CadastroLeitor>();
            services.AddTransient<CadastroEmprestimo>();

            ServiceProvider = services.BuildServiceProvider();
        }
    }
}
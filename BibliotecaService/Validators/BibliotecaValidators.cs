using Biblioteca;
using FluentValidation;

namespace BibliotecaService.Validators
{
    public class CategoriaValidator : AbstractValidator<Categoria>
    {
        public CategoriaValidator()
        {
            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("Nome da categoria deve ser informado!")
                .MaximumLength(50).WithMessage("Nome da categoria deve ter no máximo 50 caracteres!");
        }
    }

    public class LivroValidator : AbstractValidator<Livro>
    {
        public LivroValidator()
        {
            RuleFor(l => l.Titulo)
                .NotEmpty().WithMessage("Título deve ser informado!")
                .MaximumLength(100).WithMessage("Título deve ter no máximo 100 caracteres!");

            RuleFor(l => l.Autor)
                .NotEmpty().WithMessage("Autor deve ser informado!")
                .MaximumLength(100).WithMessage("Autor deve ter no máximo 100 caracteres!");

            RuleFor(l => l.AnoPublicacao)
                .InclusiveBetween(1000, DateTime.Now.Year)
                .WithMessage("Ano de publicação deve estar entre 1000 e o ano atual!");

            RuleFor(l => l.Categoria)
                .NotNull().WithMessage("Categoria deve ser informada!");
        }
    }

    public class LeitorValidator : AbstractValidator<Leitor>
    {
        public LeitorValidator()
        {
            RuleFor(l => l.Nome)
                .NotEmpty().WithMessage("Nome deve ser informado!")
                .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres!");

            RuleFor(l => l.Cpf)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("CPF deve ser informado!")
                .Matches(@"^\d{11}$").WithMessage("CPF deve ter 11 números, sem pontos ou traço!");

            RuleFor(l => l.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("E-mail deve ser informado!")
                .EmailAddress().WithMessage("E-mail inválido!");

            RuleFor(l => l.Telefone)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Telefone deve ser informado!")
                .Matches(@"^\d{10,11}$").WithMessage("Telefone deve ter 10 ou 11 números, com DDD e sem símbolos!");
        }
    }

    public class EmprestimoValidator : AbstractValidator<Emprestimo>
    {
        public EmprestimoValidator()
        {
            RuleFor(e => e.Leitor)
                .NotNull().WithMessage("Leitor deve ser informado!");

            RuleFor(e => e.Livro)
                .NotNull().WithMessage("Livro deve ser informado!");

            RuleFor(e => e.DataEmprestimo)
                .Must(data => data <= DateTime.Now.AddMinutes(1))
                .WithMessage("Data do empréstimo não pode ser futura!");

            RuleFor(e => e.DataPrevistaDevolucao)
                .Must((emprestimo, prevista) => prevista > emprestimo.DataEmprestimo)
                .WithMessage("A data prevista de devolução deve ser depois da data do empréstimo!");

            RuleFor(e => e.DataDevolucao)
                .Must((emprestimo, devolucao) => devolucao is null || devolucao >= emprestimo.DataEmprestimo)
                .WithMessage("A data de devolução não pode ser antes da data do empréstimo!");
        }
    }
}
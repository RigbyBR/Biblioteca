using Biblioteca;
using BibliotecaApp.Base;
using BibliotecaApp.Models;
using BibliotecaService.Base;
using BibliotecaService.Validators;

namespace BibliotecaApp.Cadastros
{
    public class CadastroEmprestimo : CadastroBase
    {
        private readonly IBaseService<Emprestimo> _emprestimoService;
        private readonly IBaseService<Livro> _livroService;
        private readonly IBaseService<Leitor> _leitorService;

        private readonly ComboBox cboLeitor = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cboLivro = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtRetirada = new() { Width = 150, ReadOnly = true };
        private readonly DateTimePicker dtpPrevisao = new() { Width = 150, Format = DateTimePickerFormat.Short };

        public CadastroEmprestimo(
            IBaseService<Emprestimo> emprestimoService,
            IBaseService<Livro> livroService,
            IBaseService<Leitor> leitorService)
        {
            _emprestimoService = emprestimoService;
            _livroService = livroService;
            _leitorService = leitorService;

            Text = "Empréstimos";
            AdicionaCampo("Leitor:", cboLeitor);
            AdicionaCampo("Livro (só os disponíveis):", cboLivro);
            AdicionaCampo("Data da retirada:", txtRetirada);
            AdicionaCampo("Devolver até:", dtpPrevisao);

            // Botão extra, só desta tela.
            painelBotoesConsulta.Controls.Add(CriaBotao("Devolver livro", (s, e) => Devolver()));
        }

        // Preenche as listas de leitores e de livros DISPONÍVEIS.
        private void CarregaCombos()
        {
            cboLeitor.DisplayMember = "Nome";
            cboLeitor.ValueMember = "Id";
            cboLeitor.DataSource = _leitorService.ReadAll().ToList();
            cboLeitor.SelectedIndex = -1;

            // O filtro é feito no banco: só vêm os livros com Disponivel = true.
            cboLivro.DisplayMember = "Titulo";
            cboLivro.ValueMember = "Id";
            cboLivro.DataSource = _livroService.ReadAll(livro => livro.Disponivel).ToList();
            cboLivro.SelectedIndex = -1;
        }

        protected override void Novo()
        {
            CarregaCombos();
            base.Novo();
        }

        protected override void Editar()
        {
            Aviso("Empréstimos não são editados. Para encerrar um empréstimo, " +
                  "selecione-o na tabela e clique em \"Devolver livro\".");
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _emprestimoService.ReadAll()
                .OrderByDescending(emprestimo => emprestimo.Id)
                .Select(emprestimo => new EmprestimoViewModel
                {
                    Id = emprestimo.Id,
                    Leitor = emprestimo.Leitor.Nome,
                    Livro = emprestimo.Livro.Titulo,
                    Retirada = emprestimo.DataEmprestimo.ToString("dd/MM/yyyy"),
                    DevolverAte = emprestimo.DataPrevistaDevolucao.ToString("dd/MM/yyyy"),
                    Devolucao = emprestimo.DataDevolucao?.ToString("dd/MM/yyyy") ?? "-",
                    Situacao = emprestimo.DataDevolucao is not null
                        ? "Devolvido"
                        : (emprestimo.DataPrevistaDevolucao.Date < DateTime.Today ? "Atrasado" : "Em andamento")
                })
                .ToList();
        }

        protected override void LimpaCampos()
        {
            cboLeitor.SelectedIndex = -1;
            cboLivro.SelectedIndex = -1;
            txtRetirada.Text = DateTime.Today.ToString("dd/MM/yyyy");
            dtpPrevisao.MinDate = DateTime.Today.AddDays(1);
            dtpPrevisao.Value = DateTime.Today.AddDays(7);
        }

        // Não é usado: empréstimos não têm edição (veja o método Editar acima).
        protected override void CarregarRegistro(int id)
        {
        }

        protected override void Salvar()
        {
            if (cboLeitor.SelectedValue is not int leitorId)
                throw new InvalidOperationException("Leitor deve ser informado!");
            if (cboLivro.SelectedValue is not int livroId)
                throw new InvalidOperationException("Livro deve ser informado!");

            // Busca tudo de novo no banco, na hora de salvar.
            // Não confiamos no que estava na lista da tela.
            var leitor = _leitorService.ReadById(leitorId);
            if (leitor is null)
                throw new InvalidOperationException("Leitor não encontrado.");

            var livro = _livroService.ReadById(livroId);
            if (livro is null)
                throw new InvalidOperationException("Livro não encontrado.");

            if (!livro.Disponivel)
                throw new InvalidOperationException("Este livro já está emprestado.");

            var emprestimo = new Emprestimo
            {
                Leitor = leitor,
                Livro = livro,
                DataEmprestimo = DateTime.Now,
                DataPrevistaDevolucao = dtpPrevisao.Value.Date
            };

            // O programa já "conhece" este livro, então a mudança abaixo é gravada
            // junto com o empréstimo, na mesma operação.
            livro.Disponivel = false;
            _emprestimoService.Create<EmprestimoValidator>(emprestimo);

            VoltaParaConsulta();
        }

        protected override void Deletar(int id)
        {
            var emprestimo = _emprestimoService.ReadById(id);
            if (emprestimo is not null && emprestimo.DataDevolucao is null)
                emprestimo.Livro.Disponivel = true;   // o livro volta a ficar disponível

            _emprestimoService.Delete(id);
        }

        private void Devolver()
        {
            try
            {
                var id = IdSelecionado();
                if (id is null)
                {
                    Aviso("Selecione um empréstimo na tabela!");
                    return;
                }

                var emprestimo = _emprestimoService.ReadById(id.Value);
                if (emprestimo is null)
                    throw new InvalidOperationException("Empréstimo não encontrado.");

                if (emprestimo.DataDevolucao is not null)
                {
                    Aviso("Este empréstimo já foi devolvido.");
                    return;
                }

                emprestimo.DataDevolucao = DateTime.Now;
                emprestimo.Livro.Disponivel = true;
                _emprestimoService.Update<EmprestimoValidator>(emprestimo);

                CarregaGrid();
                MessageBox.Show("Devolução registrada!", "Biblioteca",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Aviso(ex.Message);
            }
        }
    }
}
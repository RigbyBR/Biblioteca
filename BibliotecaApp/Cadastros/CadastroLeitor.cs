using Biblioteca;
using BibliotecaApp.Base;
using BibliotecaService.Base;
using BibliotecaService.Validators;

namespace BibliotecaApp.Cadastros
{
    public class CadastroLeitor : CadastroBase
    {
        private readonly IBaseService<Leitor> _leitorService;

        private readonly TextBox txtNome = new() { Width = 300, MaxLength = 100 };
        private readonly TextBox txtCpf = new() { Width = 150, MaxLength = 11 };
        private readonly TextBox txtEmail = new() { Width = 300, MaxLength = 100 };
        private readonly TextBox txtTelefone = new() { Width = 150, MaxLength = 11 };

        public CadastroLeitor(IBaseService<Leitor> leitorService)
        {
            _leitorService = leitorService;

            Text = "Leitores";
            AdicionaCampo("Nome:", txtNome);
            AdicionaCampo("CPF (só números):", txtCpf);
            AdicionaCampo("E-mail:", txtEmail);
            AdicionaCampo("Telefone (DDD + número):", txtTelefone);
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _leitorService.ReadAll().ToList();
        }

        protected override void LimpaCampos()
        {
            txtNome.Clear();
            txtCpf.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
        }

        protected override void CarregarRegistro(int id)
        {
            var leitor = _leitorService.ReadById(id);
            if (leitor is null)
                throw new InvalidOperationException("Leitor não encontrado.");

            txtNome.Text = leitor.Nome;
            txtCpf.Text = leitor.Cpf;
            txtEmail.Text = leitor.Email;
            txtTelefone.Text = leitor.Telefone;
        }

        protected override void Salvar()
        {
            Leitor leitor;
            if (IsEditMode)
            {
                var existente = _leitorService.ReadById(IdEmEdicao);
                if (existente is null)
                    throw new InvalidOperationException("Leitor não encontrado.");
                leitor = existente;
            }
            else
            {
                leitor = new Leitor();
            }

            leitor.Nome = txtNome.Text.Trim();
            leitor.Cpf = txtCpf.Text.Trim();
            leitor.Email = txtEmail.Text.Trim();
            leitor.Telefone = txtTelefone.Text.Trim();

            if (IsEditMode)
                _leitorService.Update<LeitorValidator>(leitor);
            else
                _leitorService.Create<LeitorValidator>(leitor);

            VoltaParaConsulta();
        }

        protected override void Deletar(int id)
        {
            _leitorService.Delete(id);
        }
    }
}

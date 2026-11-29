using Biblioteca;
using BibliotecaApp.Base;
using BibliotecaService.Base;
using BibliotecaService.Validators;

namespace BibliotecaApp.Cadastros
{
    public class CadastroCategoria : CadastroBase
    {
        private readonly IBaseService<Categoria> _categoriaService;

        private readonly TextBox txtNome = new() { Width = 300, MaxLength = 50 };

        public CadastroCategoria(IBaseService<Categoria> categoriaService)
        {
            _categoriaService = categoriaService;

            Text = "Categorias";
            AdicionaCampo("Nome:", txtNome);
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _categoriaService.ReadAll().ToList();
        }

        protected override void LimpaCampos()
        {
            txtNome.Clear();
        }

        protected override void CarregarRegistro(int id)
        {
            var categoria = _categoriaService.ReadById(id);
            if (categoria is null)
                throw new InvalidOperationException("Categoria não encontrada.");

            txtNome.Text = categoria.Nome;
        }

        protected override void Salvar()
        {
            Categoria categoria;
            if (IsEditMode)
            {
                var existente = _categoriaService.ReadById(IdEmEdicao);
                if (existente is null)
                    throw new InvalidOperationException("Categoria não encontrada.");
                categoria = existente;
            }
            else
            {
                categoria = new Categoria();
            }

            categoria.Nome = txtNome.Text.Trim();

            if (IsEditMode)
                _categoriaService.Update<CategoriaValidator>(categoria);
            else
                _categoriaService.Create<CategoriaValidator>(categoria);

            VoltaParaConsulta();
        }

        protected override void Deletar(int id)
        {
            _categoriaService.Delete(id);
        }
    }
}

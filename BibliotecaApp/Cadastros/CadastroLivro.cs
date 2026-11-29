using Biblioteca;
using BibliotecaApp.Base;
using BibliotecaApp.Models;
using BibliotecaService.Base;
using BibliotecaService.Validators;

namespace BibliotecaApp.Cadastros
{
    public class CadastroLivro : CadastroBase
    {
        private readonly IBaseService<Livro> _livroService;
        private readonly IBaseService<Categoria> _categoriaService;

        private readonly TextBox txtTitulo = new() { Width = 300, MaxLength = 100 };
        private readonly TextBox txtAutor = new() { Width = 300, MaxLength = 100 };
        private readonly NumericUpDown numAno = new() { Minimum = 1000, Maximum = 2100, Value = DateTime.Now.Year, Width = 100 };
        private readonly ComboBox cboCategoria = new() { Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

        public CadastroLivro(IBaseService<Livro> livroService, IBaseService<Categoria> categoriaService)
        {
            _livroService = livroService;
            _categoriaService = categoriaService;

            Text = "Livros";
            AdicionaCampo("Título:", txtTitulo);
            AdicionaCampo("Autor:", txtAutor);
            AdicionaCampo("Ano de publicação:", numAno);
            AdicionaCampo("Categoria:", cboCategoria);
        }

        // Preenche a lista de categorias do campo "Categoria".
        private void CarregaCombos()
        {
            cboCategoria.DisplayMember = "Nome";
            cboCategoria.ValueMember = "Id";
            cboCategoria.DataSource = _categoriaService.ReadAll().ToList();
            cboCategoria.SelectedIndex = -1;
        }

        protected override void Novo()
        {
            CarregaCombos();
            base.Novo();
        }

        protected override void CarregaGrid()
        {
            dataGridViewConsulta.DataSource = _livroService.ReadAll()
                .Select(livro => new LivroViewModel
                {
                    Id = livro.Id,
                    Titulo = livro.Titulo,
                    Autor = livro.Autor,
                    Ano = livro.AnoPublicacao,
                    Categoria = livro.Categoria.Nome,
                    Situacao = livro.Disponivel ? "Disponível" : "Emprestado"
                })
                .ToList();
        }

        protected override void LimpaCampos()
        {
            txtTitulo.Clear();
            txtAutor.Clear();
            numAno.Value = DateTime.Now.Year;
            cboCategoria.SelectedIndex = -1;
        }

        protected override void CarregarRegistro(int id)
        {
            CarregaCombos();

            var livro = _livroService.ReadById(id);
            if (livro is null)
                throw new InvalidOperationException("Livro não encontrado.");

            txtTitulo.Text = livro.Titulo;
            txtAutor.Text = livro.Autor;
            numAno.Value = livro.AnoPublicacao;
            cboCategoria.SelectedValue = livro.Categoria.Id;
        }

        protected override void Salvar()
        {
            if (cboCategoria.SelectedValue is not int categoriaId)
                throw new InvalidOperationException("Categoria deve ser informada!");

            // Busca a categoria de novo no banco, na hora de salvar.
            var categoria = _categoriaService.ReadById(categoriaId);
            if (categoria is null)
                throw new InvalidOperationException("Categoria não encontrada.");

            Livro livro;
            if (IsEditMode)
            {
                var existente = _livroService.ReadById(IdEmEdicao);
                if (existente is null)
                    throw new InvalidOperationException("Livro não encontrado.");
                livro = existente;
            }
            else
            {
                livro = new Livro();
            }

            livro.Titulo = txtTitulo.Text.Trim();
            livro.Autor = txtAutor.Text.Trim();
            livro.AnoPublicacao = (int)numAno.Value;
            livro.Categoria = categoria;

            if (IsEditMode)
                _livroService.Update<LivroValidator>(livro);
            else
                _livroService.Create<LivroValidator>(livro);

            VoltaParaConsulta();
        }

        protected override void Deletar(int id)
        {
            _livroService.Delete(id);
        }
    }
}

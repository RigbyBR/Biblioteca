using BibliotecaApp.Cadastros;
using BibliotecaApp.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace BibliotecaApp
{
    // Janela principal: só tem o menu. As telas abrem dentro dela.
    public class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            Text = "Sistema de Biblioteca";
            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;

            var menu = new MenuStrip();

            var menuCadastros = new ToolStripMenuItem("Cadastros");
            menuCadastros.DropDownItems.Add("Categorias", null, (s, e) => ExibeFormulario<CadastroCategoria>());
            menuCadastros.DropDownItems.Add("Livros", null, (s, e) => ExibeFormulario<CadastroLivro>());
            menuCadastros.DropDownItems.Add("Leitores", null, (s, e) => ExibeFormulario<CadastroLeitor>());

            var menuEmprestimos = new ToolStripMenuItem("Empréstimos");
            menuEmprestimos.Click += (s, e) => ExibeFormulario<CadastroEmprestimo>();

            menu.Items.Add(menuCadastros);
            menu.Items.Add(menuEmprestimos);

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        // Pede ao ConfigureDI para criar a tela escolhida e abre dentro desta janela.
        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            var formulario = ConfigureDI.ServiceProvider.GetRequiredService<TFormulario>();
            formulario.MdiParent = this;
            formulario.Show();
        }
    }
}

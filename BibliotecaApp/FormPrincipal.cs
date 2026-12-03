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

            // Aparência da biblioteca
            Tema.AplicaIcone(this);
            Tema.EstilizaMenu(menu);
            Tema.EstilizaAreaDeTrabalho(this);
        }

        // Pede ao ConfigureDI para criar a tela escolhida e abre dentro desta janela.
        private void ExibeFormulario<TFormulario>() where TFormulario : Form
        {
            // Se a tela já está aberta, só traz ela para a frente.
            var aberto = MdiChildren.OfType<TFormulario>().FirstOrDefault();
            if (aberto is not null)
            {
                if (aberto.WindowState == FormWindowState.Minimized)
                    aberto.WindowState = FormWindowState.Normal;
                aberto.Activate();
                return;
            }

            var formulario = ConfigureDI.ServiceProvider.GetRequiredService<TFormulario>();
            formulario.MdiParent = this;
            formulario.Show();
            CentralizaNaAreaDeTrabalho(formulario);
        }

        // Coloca a janela no meio da área cinza (a "mesa") da janela principal.
        private void CentralizaNaAreaDeTrabalho(Form formulario)
        {
            var area = Controls.OfType<MdiClient>().FirstOrDefault();
            if (area is null)
                return;

            var x = Math.Max(0, (area.ClientSize.Width - formulario.Width) / 2);
            var y = Math.Max(0, (area.ClientSize.Height - formulario.Height) / 2);
            formulario.Location = new Point(x, y);
        }
    }
}

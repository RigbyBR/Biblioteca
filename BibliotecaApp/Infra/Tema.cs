namespace BibliotecaApp.Infra
{
    // Identidade visual da biblioteca: cores, ícone e estilo dos controles.
    // Para mudar a aparência do programa inteiro, basta mexer neste arquivo.
    public static class Tema
    {
        // ---------- Paleta de cores ----------
        public static readonly Color Madeira = ColorTranslator.FromHtml("#4E342E");        // marrom de estante
        public static readonly Color MadeiraEscura = ColorTranslator.FromHtml("#3E2723");
        public static readonly Color FundoMesa = ColorTranslator.FromHtml("#6D4C3D");      // fundo da janela principal
        public static readonly Color Pergaminho = ColorTranslator.FromHtml("#F5EBD7");     // cor de papel antigo
        public static readonly Color PergaminhoClaro = ColorTranslator.FromHtml("#FBF6EA");
        public static readonly Color Dourado = ColorTranslator.FromHtml("#C9A24D");        // detalhes
        public static readonly Color VerdeFloresta = ColorTranslator.FromHtml("#2E5E4E");  // seleção e destaque
        public static readonly Color Texto = ColorTranslator.FromHtml("#3B2A20");
        public static readonly Color LinhaDaTabela = ColorTranslator.FromHtml("#D8C8A8");

        // ---------- Ícone ----------
        // Lê o arquivo livraria.ico que fica ao lado do programa.
        public static void AplicaIcone(Form formulario)
        {
            var caminho = Path.Combine(AppContext.BaseDirectory, "livraria.ico");
            if (File.Exists(caminho))
                formulario.Icon = new Icon(caminho);
        }

        // ---------- Estilo dos controles ----------
        public static void EstilizaBotao(Button botao)
        {
            botao.FlatStyle = FlatStyle.Flat;
            botao.BackColor = Madeira;
            botao.ForeColor = Pergaminho;
            botao.Cursor = Cursors.Hand;
            botao.FlatAppearance.BorderColor = Dourado;
            botao.FlatAppearance.BorderSize = 1;
            botao.FlatAppearance.MouseOverBackColor = VerdeFloresta;
            botao.FlatAppearance.MouseDownBackColor = MadeiraEscura;
        }

        public static void EstilizaGrade(DataGridView grade)
        {
            grade.EnableHeadersVisualStyles = false;
            grade.BackgroundColor = Pergaminho;
            grade.BorderStyle = BorderStyle.None;
            grade.GridColor = LinhaDaTabela;

            grade.ColumnHeadersDefaultCellStyle.BackColor = Madeira;
            grade.ColumnHeadersDefaultCellStyle.ForeColor = Pergaminho;
            grade.ColumnHeadersDefaultCellStyle.SelectionBackColor = Madeira;
            grade.ColumnHeadersDefaultCellStyle.SelectionForeColor = Pergaminho;

            grade.DefaultCellStyle.BackColor = PergaminhoClaro;
            grade.DefaultCellStyle.ForeColor = Texto;
            grade.DefaultCellStyle.SelectionBackColor = VerdeFloresta;
            grade.DefaultCellStyle.SelectionForeColor = Color.White;
            grade.AlternatingRowsDefaultCellStyle.BackColor = Pergaminho;
        }

        public static void EstilizaAba(TabPage aba)
        {
            aba.UseVisualStyleBackColor = false;
            aba.BackColor = Pergaminho;
            aba.ForeColor = Texto;
        }

        public static void EstilizaMenu(MenuStrip menu)
        {
            menu.Renderer = new ToolStripProfessionalRenderer(new TabelaDeCoresDoMenu());
            menu.BackColor = Madeira;
            menu.ForeColor = Pergaminho;
            menu.Font = new Font("Segoe UI", 10F);

            // Os itens que se abrem (Categorias, Livros...) precisam da cor também.
            foreach (ToolStripMenuItem item in menu.Items)
            {
                item.ForeColor = Pergaminho;
                item.DropDown.BackColor = Madeira;
                foreach (ToolStripItem subitem in item.DropDownItems)
                    subitem.ForeColor = Pergaminho;
            }
        }

        // Pinta o fundo atrás das janelas (a "mesa" da biblioteca).
        public static void EstilizaAreaDeTrabalho(Form janelaPrincipal)
        {
            var area = janelaPrincipal.Controls.OfType<MdiClient>().FirstOrDefault();
            if (area is not null)
                area.BackColor = FundoMesa;
        }
    }

    // Cores do menu (barra e itens que se abrem).
    public class TabelaDeCoresDoMenu : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => Tema.Madeira;
        public override Color MenuStripGradientEnd => Tema.Madeira;
        public override Color MenuItemSelected => Tema.VerdeFloresta;
        public override Color MenuItemSelectedGradientBegin => Tema.VerdeFloresta;
        public override Color MenuItemSelectedGradientEnd => Tema.VerdeFloresta;
        public override Color MenuItemPressedGradientBegin => Tema.MadeiraEscura;
        public override Color MenuItemPressedGradientMiddle => Tema.MadeiraEscura;
        public override Color MenuItemPressedGradientEnd => Tema.MadeiraEscura;
        public override Color MenuItemBorder => Tema.Dourado;
        public override Color MenuBorder => Tema.Dourado;
        public override Color ToolStripDropDownBackground => Tema.Madeira;
        public override Color ImageMarginGradientBegin => Tema.Madeira;
        public override Color ImageMarginGradientMiddle => Tema.Madeira;
        public override Color ImageMarginGradientEnd => Tema.Madeira;
        public override Color SeparatorDark => Tema.Dourado;
        public override Color SeparatorLight => Tema.Dourado;
    }
}
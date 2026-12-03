using BibliotecaApp.Infra;
namespace BibliotecaApp.Base
{
    // Tela-modelo: tem as duas abas (Cadastro e Consulta) e os botões.
    // Cada cadastro "herda" dela e só escreve o que é específico.
    public abstract class CadastroBase : Form
    {
        // Id do registro que está sendo editado (0 = registro novo).
        protected int IdEmEdicao = 0;
        protected bool IsEditMode => IdEmEdicao != 0;

        protected readonly TabControl tabControlCadastro = new();
        protected readonly TabPage tabPageCadastro = new("Cadastro");
        protected readonly TabPage tabPageConsulta = new("Consulta");
        protected readonly TableLayoutPanel painelCampos = new();
        protected readonly FlowLayoutPanel painelBotoesConsulta = new();
        protected readonly DataGridView dataGridViewConsulta = new();

        private int _proximaLinha = 0;

        protected CadastroBase()
        {
            Text = "Cadastro";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Tema.Pergaminho;
            ForeColor = Tema.Texto;
            Tema.AplicaIcone(this);

            // ---------- Aba Consulta: tabela + botões ----------
            dataGridViewConsulta.Dock = DockStyle.Fill;
            dataGridViewConsulta.ReadOnly = true;
            dataGridViewConsulta.AllowUserToAddRows = false;
            dataGridViewConsulta.AllowUserToDeleteRows = false;
            dataGridViewConsulta.MultiSelect = false;
            dataGridViewConsulta.RowHeadersVisible = false;
            dataGridViewConsulta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Tema.EstilizaGrade(dataGridViewConsulta);
            dataGridViewConsulta.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    Editar();
            };

            painelBotoesConsulta.Dock = DockStyle.Bottom;
            painelBotoesConsulta.AutoSize = true;
            painelBotoesConsulta.Padding = new Padding(10);
            painelBotoesConsulta.Controls.Add(CriaBotao("Novo", (s, e) => Novo()));
            painelBotoesConsulta.Controls.Add(CriaBotao("Editar", (s, e) => Editar()));
            painelBotoesConsulta.Controls.Add(CriaBotao("Excluir", (s, e) => Excluir()));

            // O controle que preenche o espaço entra primeiro.
            tabPageConsulta.Controls.Add(dataGridViewConsulta);
            tabPageConsulta.Controls.Add(painelBotoesConsulta);

            // ---------- Aba Cadastro: campos + botões ----------
            painelCampos.Dock = DockStyle.Top;
            painelCampos.AutoSize = true;
            painelCampos.ColumnCount = 2;
            painelCampos.Padding = new Padding(15);
            painelCampos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            painelCampos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var painelBotoesCadastro = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(10)
            };
            painelBotoesCadastro.Controls.Add(CriaBotao("Salvar", (s, e) => BotaoSalvar()));
            painelBotoesCadastro.Controls.Add(CriaBotao("Cancelar", (s, e) => Cancelar()));

            tabPageCadastro.Controls.Add(painelCampos);
            tabPageCadastro.Controls.Add(painelBotoesCadastro);

            Tema.EstilizaAba(tabPageCadastro);
            Tema.EstilizaAba(tabPageConsulta);

            // ---------- As duas abas ----------
            tabControlCadastro.Dock = DockStyle.Fill;
            tabControlCadastro.TabPages.Add(tabPageCadastro);   // índice 0
            tabControlCadastro.TabPages.Add(tabPageConsulta);   // índice 1
            tabControlCadastro.SelectedIndexChanged += (s, e) =>
            {
                // Sempre que entrar na aba Consulta, atualiza a tabela.
                if (tabControlCadastro.SelectedIndex == 1)
                    AtualizaGrid();
            };
            Controls.Add(tabControlCadastro);
        }

        // ---------- O que cada tela filha PRECISA escrever ----------
        protected abstract void CarregaGrid();
        protected abstract void Salvar();
        protected abstract void Deletar(int id);
        protected abstract void CarregarRegistro(int id);
        protected abstract void LimpaCampos();

        // ---------- Comportamento comum ----------
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode)
                return;

            tabControlCadastro.SelectedIndex = 1;
            if (dataGridViewConsulta.DataSource is null)
                AtualizaGrid();
        }

        protected virtual void Novo()
        {
            IdEmEdicao = 0;
            LimpaCampos();
            tabControlCadastro.SelectedIndex = 0;
        }

        protected virtual void Editar()
        {
            var id = IdSelecionado();
            if (id is null)
            {
                Aviso("Selecione um registro na tabela!");
                return;
            }

            try
            {
                IdEmEdicao = id.Value;
                CarregarRegistro(id.Value);
                tabControlCadastro.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                IdEmEdicao = 0;
                Aviso(ex.Message);
            }
        }

        private void Excluir()
        {
            var id = IdSelecionado();
            if (id is null)
            {
                Aviso("Selecione um registro na tabela!");
                return;
            }

            var resposta = MessageBox.Show("Deseja realmente excluir o registro?", "Excluir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes)
                return;

            try
            {
                Deletar(id.Value);
            }
            catch (Exception ex)
            {
                Aviso(ex.Message);
            }

            AtualizaGrid();
        }

        private void BotaoSalvar()
        {
            try
            {
                Salvar();
            }
            catch (Exception ex)
            {
                Aviso(ex.Message);
            }
        }

        private void Cancelar()
        {
            IdEmEdicao = 0;
            LimpaCampos();
            tabControlCadastro.SelectedIndex = 1;
        }

        // As telas filhas chamam isto depois de salvar com sucesso.
        protected void VoltaParaConsulta()
        {
            IdEmEdicao = 0;
            LimpaCampos();
            tabControlCadastro.SelectedIndex = 1;
        }

        private void AtualizaGrid()
        {
            try
            {
                CarregaGrid();
            }
            catch (Exception ex)
            {
                Aviso(ex.Message);
            }
        }

        // Devolve o Id da linha selecionada na tabela (ou null se não houver).
        protected int? IdSelecionado()
        {
            if (dataGridViewConsulta.SelectedRows.Count == 0)
                return null;

            return Convert.ToInt32(dataGridViewConsulta.SelectedRows[0].Cells["Id"].Value);
        }

        // Adiciona "rótulo + campo" no formulário, uma linha abaixo da outra.
        protected void AdicionaCampo(string rotulo, Control controle)
        {
            var linha = _proximaLinha++;
            painelCampos.RowCount = _proximaLinha;
            painelCampos.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var label = new Label
            {
                Text = rotulo,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(3, 8, 12, 3)
            };
            controle.Margin = new Padding(3, 5, 3, 5);

            painelCampos.Controls.Add(label, 0, linha);
            painelCampos.Controls.Add(controle, 1, linha);
        }

        protected static Button CriaBotao(string texto, EventHandler aoClicar)
        {
            var botao = new Button
            {
                Text = texto,
                AutoSize = true,
                Padding = new Padding(10, 4, 10, 4),
                Margin = new Padding(5)
            };
            botao.Click += aoClicar;
            Tema.EstilizaBotao(botao);
            return botao;
        }

        protected static void Aviso(string mensagem)
        {
            MessageBox.Show(mensagem, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
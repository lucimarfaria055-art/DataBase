using System;
using System.Drawing;
using System.Windows.Forms;

namespace Parkour2D
{
    public partial class FormDb : Form
    {
        // Painel de Abas principal
        private TabControl tabControl = new TabControl();
        private TabPage tabCriar = new TabPage("Criar Registro");
        private TabPage tabBuscar = new TabPage("Buscar Memória");

        // Componentes da Aba de Criação
        private TextBox txtNomeArquivo = new TextBox();
        private ComboBox cbTipoDado = new ComboBox();
        private Button btnCriar = new Button();
        private Label lblChaveGerada = new Label();

        // Componentes da Aba de Busca
        private TextBox txtBuscaMemoria = new TextBox();
        private ListBox listSugestoes = new ListBox();
        private Button btnBuscar = new Button();

        public FormDb()
        {
            // Configurando nossa janela principal estilo Dark Mode
            this.Text = "Banco de Dados NoSQL - Chave/Memória";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 45);
            this.ForeColor = Color.White;

            ConfigurarDesign();
            AtualizarListaDeSugestoes();
        }

        private void ConfigurarDesign()
        {
            // Ajustando o painel de abas para preencher a tela inteira
            tabControl.Dock = DockStyle.Fill;
            tabControl.Controls.Add(tabCriar);
            tabControl.Controls.Add(tabBuscar);
            tabCriar.BackColor = Color.FromArgb(35, 35, 50);
            tabBuscar.BackColor = Color.FromArgb(35, 35, 50);
            this.Controls.Add(tabControl);

            // ==================== CAMPOS DA ABA: CRIAR REGISTRO ====================
            Label lblNome = new Label { Text = "Nome do Arquivo:", Location = new Point(30, 30), Size = new Size(200, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtNomeArquivo.Location = new Point(30, 55);
            txtNomeArquivo.Size = new Size(300, 25);
            txtNomeArquivo.BackColor = Color.FromArgb(20, 20, 30);
            txtNomeArquivo.ForeColor = Color.White;

            Label lblTipo = new Label { Text = "Tipo do Dado:", Location = new Point(30, 100), Size = new Size(200, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            cbTipoDado.Location = new Point(30, 125);
            cbTipoDado.Size = new Size(150, 25);
            cbTipoDado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbTipoDado.Items.AddRange(new string[] { "String", "Numero" });
            cbTipoDado.SelectedIndex = 0;
            cbTipoDado.BackColor = Color.FromArgb(20, 20, 30);
            cbTipoDado.ForeColor = Color.White;

            btnCriar.Text = "Criar Registro";
            btnCriar.Location = new Point(30, 180);
            btnCriar.Size = new Size(200, 35);
            btnCriar.BackColor = Color.ForestGreen;
            btnCriar.FlatStyle = FlatStyle.Flat;
            btnCriar.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCriar.Click += BtnCriar_Click;

            lblChaveGerada.Location = new Point(30, 240);
            lblChaveGerada.Size = new Size(500, 80);
            lblChaveGerada.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblChaveGerada.ForeColor = Color.DeepSkyBlue;

            tabCriar.Controls.AddRange(new Control[] { lblNome, txtNomeArquivo, lblTipo, cbTipoDado, btnCriar, lblChaveGerada });

            // ==================== CAMPOS DA ABA: BUSCAR MEMÓRIA ====================
            Label lblBusca = new Label { Text = "Digite a chave de Memória (XXXX-XXXX):", Location = new Point(30, 30), Size = new Size(400, 20), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtBuscaMemoria.Location = new Point(30, 55);
            txtBuscaMemoria.Size = new Size(250, 25);
            txtBuscaMemoria.BackColor = Color.FromArgb(20, 20, 30);
            txtBuscaMemoria.ForeColor = Color.White;
            txtBuscaMemoria.TextChanged += TxtBuscaMemoria_TextChanged;

            btnBuscar.Text = "Acessar";
            btnBuscar.Location = new Point(295, 53);
            btnBuscar.Size = new Size(120, 28);
            btnBuscar.BackColor = Color.DodgerBlue;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnBuscar.Click += BtnBuscar_Click;

            Label lblSugestao = new Label { Text = "Histórico / Sugestões:", Location = new Point(30, 100), Size = new Size(350, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            listSugestoes.Location = new Point(30, 125);
            listSugestoes.Size = new Size(385, 250);
            listSugestoes.BackColor = Color.FromArgb(20, 20, 30);
            listSugestoes.ForeColor = Color.LightGreen;
            listSugestoes.Font = new Font("Consolas", 11, FontStyle.Bold);
            listSugestoes.SelectedIndexChanged += (s, e) => {
                if (listSugestoes.SelectedItem != null) txtBuscaMemoria.Text = listSugestoes.SelectedItem.ToString();
            };

            tabBuscar.Controls.AddRange(new Control[] { lblBusca, txtBuscaMemoria, btnBuscar, lblSugestao, listSugestoes });
        }

        private void BtnCriar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomeArquivo.Text))
            {
                MessageBox.Show("Dê um nome para o seu arquivo antes de continuar!", "Aviso");
                return;
            }

            string chave = DatabaseManager.GerarChaveMemoria();
            string tipo = cbTipoDado.SelectedItem?.ToString() ?? "String";
            string conteudoInserido = "";

            if (tipo == "String")
            {
                conteudoInserido = AbrirBlocoNotas(txtNomeArquivo.Text);
            }
            else
            {
                conteudoInserido = AbrirCampoNumero(txtNomeArquivo.Text);
                if (conteudoInserido == null) return; // Se fechou ou cancelou
            }

            // Grava os dados estruturados no JSON usando o DatabaseManager
            var novaLinha = new DataRow { NomeArquivo = txtNomeArquivo.Text, Tipo = tipo, Conteudo = conteudoInserido };
            DatabaseManager.SalvarRegistro(chave, novaLinha);

            lblChaveGerada.Text = $"SALVO COM SUCESSO!\n\nChave de Memória gerada:\n➡ {chave}";
            txtNomeArquivo.Clear();
            
            AtualizarListaDeSugestoes();
        }

        private void BtnBuscar_Click(object? sender, EventArgs e)
        {
            var banco = DatabaseManager.CarregarBanco();
            string chaveDigitada = txtBuscaMemoria.Text.Trim().ToUpper();

            if (banco.ContainsKey(chaveDigitada))
            {
                var registro = banco[chaveDigitada];
                if (registro.Tipo == "String")
                {
                    // Reabre o bloco de notas trazendo o texto gravado para ver ou editar
                    string novoTexto = AbrirBlocoNotas(registro.NomeArquivo, registro.Conteudo);
                    registro.Conteudo = novoTexto;
                    DatabaseManager.SalvarRegistro(chaveDigitada, registro); // Atualiza se foi modificado
                }
                else
                {
                    MessageBox.Show($"Arquivo: {registro.NomeArquivo}\nTipo: Número\n\nValor Guardado: {registro.Conteudo}", "Consulta Realizada");
                }
            }
            else
            {
                MessageBox.Show("Essa chave de Memória não foi encontrada!", "Erro de Busca");
            }
        }

        private void TxtBuscaMemoria_TextChanged(object? sender, EventArgs e)
        {
            // Filtro dinâmico: sugere as chaves na hora enquanto o usuário digita
            string busca = txtBuscaMemoria.Text.Trim().ToUpper();
            string[] todasAsChaves = DatabaseManager.ObterListaDeMemorias();

            listSugestoes.Items.Clear();
            foreach (var chave in todasAsChaves)
            {
                if (chave.Contains(busca)) listSugestoes.Items.Add(chave);
            }
        }

        private void AtualizarListaDeSugestoes()
        {
            listSugestoes.Items.Clear();
            listSugestoes.Items.AddRange(DatabaseManager.ObterListaDeMemorias());
        }

        // Simula um Bloco de Notas dinâmico que fecha e salva ao apertar ENTER
        private string AbrirBlocoNotas(string nome, string conteudoInicial = "")
        {
            Form formTexto = new Form { Text = $"Bloco de Notas - {nome}", Size = new Size(500, 400), StartPosition = FormStartPosition.CenterParent };
            TextBox txtTexto = new TextBox { Multiline = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical, Text = conteudoInicial, Font = new Font("Consolas", 11) };
            Button btnSalvar = new Button { Text = "Aperte ENTER para Salvar e Sair", Dock = DockStyle.Bottom, Height = 40, BackColor = Color.DarkSlateBlue, ForeColor = Color.White };
            
            btnSalvar.Click += (s, e) => formTexto.DialogResult = DialogResult.OK;
            formTexto.Controls.Add(txtTexto);
            formTexto.Controls.Add(btnSalvar);
            formTexto.AcceptButton = btnSalvar; // Associa o botão Salvar à tecla ENTER da janela

            formTexto.ShowDialog();
            return txtTexto.Text;
        }

        // Cria uma janelinha para guardar dados numéricos controlados
        private string? AbrirCampoNumero(string nome)
        {
            Form formNum = new Form { Text = $"Inserir Número - {nome}", Size = new Size(320, 150), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            Label lblMsg = new Label { Text = "Insira o número desejado:", Location = new Point(20, 15), Size = new Size(200, 20) };
            NumericUpDown inputNum = new NumericUpDown { Location = new Point(20, 40), Size = new Size(260, 25), Maximum = 999999999, Minimum = -999999999 };
            Button btnOk = new Button { Text = "Salvar (Enter)", Location = new Point(180, 75), Size = new Size(100, 25) };

            btnOk.Click += (s, e) => formNum.DialogResult = DialogResult.OK;
            formNum.Controls.AddRange(new Control[] { lblMsg, inputNum, btnOk });
            formNum.AcceptButton = btnOk;

            if (formNum.ShowDialog() == DialogResult.OK) return inputNum.Value.ToString();
            return null;
        }
    }
}
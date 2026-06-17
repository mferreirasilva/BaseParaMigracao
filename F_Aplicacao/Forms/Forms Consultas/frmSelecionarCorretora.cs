using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Consultas
{

    public partial class frmSelecionarCorretora : Form
    {
        public Corretora CorretoraSelecionado { get; set; }
        private ConexaoDados conexao;

        public frmSelecionarCorretora( AcaoNaTela acaoNaTela, ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
            if (acaoNaTela == AcaoNaTela.Null)
            {
                //chkAtivo.Visible = false;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                ActiveControl = txtPesquisar;
            }
        }

        private void CarregaDataGrid(Corretora_C corretora_c)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = corretora_c;
            //dataGrid.Update();
            //dataGrid.Refresh();
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdCorretora", "DesCorretora", "Banco", "Agencia", "Conta", "Ativo",  });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Banco", "Agência", "Conta", "Ativo" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 80, 200, 100, 100, 100, 80  });
        }

        private void CarregaDados()
        {
            var corretora_N = new Corretora_N(conexao);
            var corretora_C = new Corretora_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                corretora_C = corretora_N.CarregaDados(codigoDigitado, descricaoNull);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);
                corretora_C = corretora_N.CarregaDados(codigoNull, novoTexto);
            }
            CarregaDataGrid(corretora_C);
            txtPesquisar.Focus();
        }

        private void Novo()
        {
            frmCadastroCorretora cadastroCorretora = new frmCadastroCorretora(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastroCorretora.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                CarregaDados();
            }
        }

        private void Alterar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Corretora CorretoraSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Corretora);
            frmCadastroCorretora CorretoraAlterar = new frmCadastroCorretora(AcaoNaTela.Alterar, CorretoraSelecionado, conexao);
            DialogResult dialogResult = CorretoraAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = CorretoraSelecionado.IdCorretora.ToString();
                CarregaDados();
            }
        }

        private void Excluir()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            DialogResult resultado = MFMessageBox.Show("Tem certeza que deseja excluir o registro?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
            {
                return;
            }
            Corretora CorretoraSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Corretora);
            try
            {
                new Corretora_N(conexao).Excluir(CorretoraSelecionado);
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPesquisar.Clear();
                CarregaDados();
            }
            catch (Exception ex)
            {
                MFMessageBox.Show("Não foi possível excluir. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Consultar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Corretora CorretoraSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Corretora);
            frmCadastroCorretora CorretoraConsultar = new frmCadastroCorretora(AcaoNaTela.Consultar, CorretoraSelecionado, conexao);
            CorretoraConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            CorretoraSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Corretora);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnPesquisar_Click_1(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void btnnovo_Click_1(object sender, EventArgs e)
        {
            Novo();
        }

        private void btnAlterar_Click_1(object sender, EventArgs e)
        {
            Alterar();
        }

        private void btnExcluir_Click_1(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnCosultar_Click_1(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnImprimir_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void btnSair_Click_1(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.No;
            Close();
        }

        private void txtPesquisar_TextChanged_1(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void frmSelecionarCorretora_Load_1(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            CarregaDados();
        }

        private void frmSelecionarCorretora_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F2)
            {
                Novo();
            }

            if (e.KeyCode == Keys.F3)
            {
                Alterar();
            }

            if (e.KeyCode == Keys.F4)
            {
                Excluir();
            }

            if (e.KeyCode == Keys.F5)
            {
                Consultar();
            }

            if (e.KeyCode == Keys.F6)
            {
                MFMessageBox.Show("Imprimir");
            }

            if (e.KeyCode == Keys.F7)
            {
                CarregaDados();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}

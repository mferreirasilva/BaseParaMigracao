using System;
using System.Collections.Generic;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmSelecionarDespesa : Form
    {
        public Despesa despesaSelecionada { get; set; }
        private ConexaoDados conexao;

        public frmSelecionarDespesa(AcaoNaTela acaoNaTela, ConexaoDados cx)
        {
            this.conexao = cx;
            InitializeComponent();
            if (acaoNaTela == AcaoNaTela.Null)
            {
                chkAtivo.Visible = false;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                ActiveControl = txtPesquisar;
            }
        }

        private void CarregaDataGrid(Despesa_C despesa_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = despesa_C;
          
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdDesp", "DescDesp", "DescCategoria", "DescComprador", "TipoDesp", "NomeTipoDesp", "Ativo" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Categoria", "Comprador", "Cod. Tipo", "Tipo Despesa", "Ativo" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 70, 230, 170, 86, 100, 130, 70 });
        }

        private void CarregaDados(int? ativo)
        {
            var despesa_N = new Despesa_N(conexao);
            var despesa_C = new Despesa_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;

            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                despesa_C = despesa_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }

            else
            {
                despesa_C = despesa_N.CarregaDados(codigoNull, txtPesquisar.Text, ativo);
            }
            CarregaDataGrid(despesa_C);
            txtPesquisar.Focus();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            despesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Despesa);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void SelecionarRegistro()
        {
            Despesa despesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Despesa);
            frmCadastrarDespesa despesaAlterar = new frmCadastrarDespesa(AcaoNaTela.Consultar, despesaSelecionada, conexao);
            DialogResult dialogResult = despesaAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                Status();
            }
        }

        private void Novo()
        {
            frmCadastrarDespesa cadastrarDespesa = new frmCadastrarDespesa(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastrarDespesa.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                Status();
            }
        }

        private void Alterar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Despesa despesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Despesa);
            frmCadastrarDespesa despesaAlterar = new frmCadastrarDespesa(AcaoNaTela.Alterar, despesaSelecionada, conexao);
            DialogResult dialogResult = despesaAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = despesaSelecionada.IdDesp.ToString();
                Status();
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
            Despesa despesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Despesa);
            try
            {
                new Despesa_N(conexao).Excluir(despesaSelecionada);
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPesquisar.Clear();
                Status();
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
            Despesa despesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Despesa);
            frmCadastrarDespesa despesaConsultar = new frmCadastrarDespesa(AcaoNaTela.Consultar, despesaSelecionada, conexao);
            despesaConsultar.ShowDialog();
        }

        private void Status()
        {
            int listarAtivos;
            if (chkAtivo.Checked == true)
                listarAtivos = 0;
            else
                listarAtivos = 1;
            CarregaDados(listarAtivos);
        }

        private void frmSelecionarDespesa_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            int ativo = 1;
            CarregaDados(ativo);
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Status();
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            Novo();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            Alterar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnCosultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MFMessageBox.Show("Imprimir");
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void txtPesquisar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Status();
        }

        private void frmSelecionarDespesa_KeyDown(object sender, KeyEventArgs e)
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
                Status();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }
    }


}

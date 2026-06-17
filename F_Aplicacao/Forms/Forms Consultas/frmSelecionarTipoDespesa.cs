using System;
using System.Collections.Generic;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Forms.Forms_Exec;
using F_Aplicacao.Classes;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmSelecionarTipoDespesa : Form
    {
        public Tipo_Despesa tipoDespesaSelecionada { get; set; }
        private ConexaoDados conexao;
        public frmSelecionarTipoDespesa(AcaoNaTela acaoNaTela, ConexaoDados cx)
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

        private void CarregaDataGrid(Tipo_Despesa_C tipoDespesa_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = tipoDespesa_C;

            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdTipoDesp", "DescTipoDesp", "PercTipoDesp", "Ativo", "CodUserLanc", "UserLanc", "DataLanc", "CodUserAlt", "UserAlt", "DataAlt" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "% Desp. Mês", "Ativo", "Cod. User. Lanc.", "Nome User. Lanc.", "Data Lanc.", "Cod. User. Alt.", "Nome User. Alt.", "Data Alt." });
            this.dataGrid.Columns[2].DefaultCellStyle.Format = "N2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 70, 200, 125, 70, 145, 170, 130, 130, 150, 70, 150, 200 });
        }

        private void CarregaDados(int? ativo)
        {
            var tipoDespesa_N = new Tipo_Despesa_N(conexao);
            var tipoDespesa_C = new Tipo_Despesa_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            double percentualTotal = 0;
            txtTotalPerc.Clear();

            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                tipoDespesa_C = tipoDespesa_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }

            else
            {
                tipoDespesa_C = tipoDespesa_N.CarregaDados(codigoNull, txtPesquisar.Text, ativo);
            }

            foreach (var item in tipoDespesa_C)
            {
                percentualTotal += item.PercTipoDesp;
            }

            string percentualConvertido = percentualTotal.ToString("N2");
            txtTotalPerc.Text = percentualConvertido;

            CarregaDataGrid(tipoDespesa_C);
            txtPesquisar.Focus();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Tipo_Despesa tipoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Tipo_Despesa);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void SelecionarRegistro()
        {
            Tipo_Despesa tipoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Tipo_Despesa);
            frmCadastroTipoDespesa tipoDespesaAlterar = new frmCadastroTipoDespesa(AcaoNaTela.Consultar, tipoDespesaSelecionada, conexao);
            DialogResult dialogResult = tipoDespesaAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                Status();
            }
        }

        private void Novo()
        {
            frmCadastroTipoDespesa cadastrarTipoDespesa = new frmCadastroTipoDespesa(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastrarTipoDespesa.ShowDialog();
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
            Tipo_Despesa tipoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Tipo_Despesa);
            frmCadastroTipoDespesa tipoDespesaAlterar = new frmCadastroTipoDespesa(AcaoNaTela.Alterar, tipoDespesaSelecionada, conexao);
            DialogResult dialogResult = tipoDespesaAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = tipoDespesaSelecionada.IdTipoDesp.ToString();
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
            Tipo_Despesa tipoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Tipo_Despesa);
            try
            {
                new Tipo_Despesa_N(conexao).Excluir(tipoDespesaSelecionada);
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
            Tipo_Despesa tipoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Tipo_Despesa);
            frmCadastroTipoDespesa despesaConsultar = new frmCadastroTipoDespesa(AcaoNaTela.Consultar, tipoDespesaSelecionada, conexao);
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



        private void frmSelecionarTipoDespesa_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            int ativo = 1;
            CarregaDados(ativo);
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

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            MFMessageBox.Show("Imprimir");
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Status();
        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void txtPesquisar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Status();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarTipoDespesa_KeyDown(object sender, KeyEventArgs e)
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

        private void txtTotalPerc_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBocPercentual(txtTotalPerc);
        }
    }
}

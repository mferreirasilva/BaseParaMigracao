using C_Acesso_a_Dados;
using C_Modelo;
using C_Negocios;
using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmSelecionarFormaPagto : Form
    {
        private ConexaoDados conexao;
        public FormaPagamento_M formaPagamentoSelecionado { get; set; }

        public frmSelecionarFormaPagto(AcaoNaTela acaoNaTela, ConexaoDados cx)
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

        private void CarregaDataGrid(FormaPagmento_L formaPagamento_MC)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = formaPagamento_MC;
            var formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "CodPagto", "NomPagto", "TipoPagto", "Ativo" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Cartão Crédito", "Ativo" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 80, 400, 176, 80  });
        }

        private void CarregaDados(int ativo)
        {
            var formaPagamento_N = new FormaPagamento_N(conexao);
            var formaPagamento_MC = new FormaPagmento_L();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;

            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                formaPagamento_MC = formaPagamento_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }

            else
            {
                formaPagamento_MC = formaPagamento_N.CarregaDados(codigoNull, txtPesquisar.Text, ativo);
            }
            CarregaDataGrid(formaPagamento_MC);
            txtPesquisar.Focus();
        }

        private void Novo()
        {
            var cadastroFormaPagto = new frmCadastroFormaPagto(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastroFormaPagto.ShowDialog();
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
            var formaPagamentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as FormaPagamento_M);
            var FormaPagamentoAlterar = new frmCadastroFormaPagto(AcaoNaTela.Alterar, formaPagamentoSelecionado, conexao);
            DialogResult dialogResult = FormaPagamentoAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = formaPagamentoSelecionado.CodPagto.ToString();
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
            var formaPagamentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as FormaPagamento_M);
            if (formaPagamentoSelecionado.CodPagto == 1 || formaPagamentoSelecionado.NomPagto == "Pendente")
            {
                MFMessageBox.Show("Registro 1 - Pendente não pode ser excluído, pois é reservado pelo Sistema", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            try
            {
                new FormaPagamento_N(conexao).Excluir(formaPagamentoSelecionado);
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
            var formaPagamentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as FormaPagamento_M);
            var formaPagamentoConsultar = new frmCadastroFormaPagto(AcaoNaTela.Consultar, formaPagamentoSelecionado, conexao);
            formaPagamentoConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            formaPagamentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as FormaPagamento_M);
            DialogResult = System.Windows.Forms.DialogResult.OK;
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
            DialogResult = System.Windows.Forms.DialogResult.No;
            Close();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarFormaPagto_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            Status();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void dataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SelecaoRegistro();
        }

        private void frmSelecionarFormaPagto_KeyDown(object sender, KeyEventArgs e)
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

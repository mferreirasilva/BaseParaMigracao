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
    public partial class frmSelecionarTipoInvestimento : Form
    {
        public TipoInvestimento tipoInvestimentoSelecionado { get; set; }

        private ConexaoDados conexao;

        public frmSelecionarTipoInvestimento(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void CarregaDataGrid(TipoInvestimento_C tipoInvestimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = tipoInvestimento_C;
            //dataGrid.Update();
            //dataGrid.Refresh();
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdTipInv", "TipInvDsc", "TipInvCat", "Ativo", });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Categoria Investimento", "Ativo" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 80, 402, 190, 80 });
        }

        private void CarregaDados(int ativo)
        {
            var tipoInvestimento_N = new TipoInvestimento_N(conexao);
            var tipoInvestimento_C = new TipoInvestimento_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                tipoInvestimento_C = tipoInvestimento_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);
                tipoInvestimento_C = tipoInvestimento_N.CarregaDados(codigoNull, novoTexto, ativo);
            }
            CarregaDataGrid(tipoInvestimento_C);
            txtPesquisar.Focus();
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

        private void Novo()
        {
            frmCadastroTipoInv cadastroTipoInv = new frmCadastroTipoInv(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastroTipoInv.ShowDialog();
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
            TipoInvestimento tipoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as TipoInvestimento);
            frmCadastroTipoInv cadastroTipoInvAlterar = new frmCadastroTipoInv(AcaoNaTela.Alterar, tipoInvestimentoSelecionado, conexao);
            DialogResult dialogResult = cadastroTipoInvAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = tipoInvestimentoSelecionado.IdTipInv.ToString();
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
            TipoInvestimento tipoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as TipoInvestimento);
            try
            {
                new TipoInvestimento_N(conexao).Excluir(tipoInvestimentoSelecionado);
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
            TipoInvestimento tipoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as TipoInvestimento);
            frmCadastroTipoInv tipoInvestimentoConsultar = new frmCadastroTipoInv(AcaoNaTela.Consultar, tipoInvestimentoSelecionado, conexao);
            tipoInvestimentoConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            tipoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as TipoInvestimento);
            DialogResult = System.Windows.Forms.DialogResult.OK;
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

        private void btnImprimir_Click(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarTipoInvestimento_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            int ativo = 1;
            CarregaDados(ativo);
        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarTipoInvestimento_KeyDown(object sender, KeyEventArgs e)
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
                //CarregaDados();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}


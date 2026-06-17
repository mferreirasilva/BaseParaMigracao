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
    public partial class frmSelecionarProdutoInv : Form
    {
        public ProdutoInv investimentoSelecionado { get; set; }

        private ConexaoDados conexao;

        public frmSelecionarProdutoInv(AcaoNaTela acaoNaTela, ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
            if (acaoNaTela == AcaoNaTela.Null)
            {
                chkAtivo.Visible = false;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                ActiveControl = txtPesquisar;
            }
        }

        private void CarregaDataGrid(ProdutoInv_C investimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = investimento_C;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdPrdInv", "PrdDsc", "PrdTipo", "PrdDescTipo", "CatInv", "Ativo", });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Cod. Tipo", "Tipo Investimento", "Categoria Inv.", "Ativo" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 70, 224, 94, 150, 140, 75 });
        }

        private void CarregaDados(int ativo)
        {
            var investimento_N = new ProdutoInv_N(conexao);
            var investimento_C = new ProdutoInv_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                investimento_C = investimento_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);
                investimento_C = investimento_N.CarregaDados(codigoNull, novoTexto, ativo);
            }
            CarregaDataGrid(investimento_C);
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
            frmCadastroProdutoInv cadastroInv = new frmCadastroProdutoInv(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastroInv.ShowDialog();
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
            ProdutoInv investimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ProdutoInv);
            frmCadastroProdutoInv cadastroinvAlterar = new frmCadastroProdutoInv(AcaoNaTela.Alterar, investimentoSelecionado, conexao);
            DialogResult dialogResult = cadastroinvAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = investimentoSelecionado.IdPrdInv.ToString();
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
            ProdutoInv investimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ProdutoInv);
            try
            {
                new ProdutoInv_N(conexao).Excluir(investimentoSelecionado);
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
            ProdutoInv investimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ProdutoInv);
            frmCadastroProdutoInv tipoInvestimentoConsultar = new frmCadastroProdutoInv(AcaoNaTela.Consultar, investimentoSelecionado, conexao);
            tipoInvestimentoConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            investimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ProdutoInv);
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

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarInvestimento_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            int ativo = 1;
            CarregaDados(ativo);
        }

        private void frmSelecionarInvestimento_KeyDown(object sender, KeyEventArgs e)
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

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }
    }
}

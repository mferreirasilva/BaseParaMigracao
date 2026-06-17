using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmPainelDespesasVenc : Form
    {
        public LancamentoDespesa lancamentoDespesaSelecionada { get; set; }
        public int codigo = 0;

        private ConexaoDados conexao;

        public frmPainelDespesasVenc(ConexaoDados cx)
        {         
            this.conexao = cx;
            InitializeComponent();
            IniciarTela();
        }

        //private ConexaoDados conexao;

        private void IniciarTela()
        {
            txtDataVenc.Text = DateTime.Now.ToShortDateString();
            CarregaDataGridPaiel();
            CalcularDespesasVenc();        
        }

        private void CarregaDataGridPaiel()
        {
            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            //LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
            PagamentoDespesa_A pagamentoDespesa_A = new PagamentoDespesa_A(cx);
            SortableBindingList<LancamentoDespesa> listaLancamentos = new SortableBindingList<LancamentoDespesa>(pagamentoDespesa_A.Consultas(Convert.ToDateTime(txtDataVenc.Text), 1, null, "",1));
            dataGrid.DataSource = null;
            dataGrid.DataSource = listaLancamentos;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdDesp", "DataDesp", "DataVenc", "DescDesp", "CatDesp", "DetDesp", "ValTotal", "NomComp" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Dt.Despesa", "Vencimento", "Despesa", "Categoria", "Descrição", "Valor R$", "Comprador" });
            this.dataGrid.Columns[16].DefaultCellStyle.Format = "c2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 60, 85, 85, 133, 110, 289, 100, 100 });
            this.dataGrid.Sort(dataGrid.Columns[2], ListSortDirection.Descending);
          
        }

        private void CalcularDespesasVenc()
        {
            double dblContasNaoPagas = 0;
            FormataMoeda formataMoeda = new FormataMoeda();
            foreach (DataGridViewRow linha in dataGrid.Rows)
            {
                dblContasNaoPagas += Convert.ToDouble(linha.Cells[16].Value);
                if(dblContasNaoPagas > 0.01)
                {
                    txtContasPagar.Text = dblContasNaoPagas.ToString();
                    FormataTextMoney.ToMoney(txtContasPagar, "C2");
                }      
            }
            if (dblContasNaoPagas == 0)
            {
                txtContasPagar.Text = "R$ 0,00";
            }
        }

        private void frmPainelDespesasVenc_Load(object sender, EventArgs e)
        {
            IniciarTela();
        }

        private void txtDataVenc_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            txtDataVenc.Text = DateTime.Now.ToShortDateString();
        }

        private void SelecaoRegistro(AcaoNaTela acaoNaTelaSelecionada)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            lancamentoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoDespesa);
            frmLancamentoDespesa frmLancamentoDespesa = new frmLancamentoDespesa(acaoNaTelaSelecionada, lancamentoDespesaSelecionada, cx);
            DialogResult dialogResult = frmLancamentoDespesa.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                CarregaDataGridPaiel();
                CalcularDespesasVenc();
            }
        }

        //Utilizado para identificar a linha selecionada e carregar as informações para Alterar, Excluir e Consultar
        private void RegistroSelecionado(AcaoNaTela acaoNaTelaSelecionada)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            LancamentoDespesa lancamentoDespesa = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoDespesa);
            frmLancamentoDespesa frmLancamentoDespesa = new frmLancamentoDespesa(acaoNaTelaSelecionada, lancamentoDespesa, conexao);
            DialogResult dialogResult = frmLancamentoDespesa.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                CarregaDataGridPaiel();
            }
        }

        private void Alterar()
        {
            RegistroSelecionado(AcaoNaTela.Alterar);   
        }

        private void dataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Alterar();
            CalcularDespesasVenc();
        }
    }
}

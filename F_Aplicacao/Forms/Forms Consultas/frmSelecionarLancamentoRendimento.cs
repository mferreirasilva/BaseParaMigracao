using C_Acesso_a_Dados;
using C_Modelo;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmSelecionarLancamentoRendimento : Form
    {
        public int codigo = 0;
        private ConexaoDados conexao;

        public frmSelecionarLancamentoRendimento(ConexaoDados cx)
        {
            this.conexao = cx;
            InitializeComponent();
        }

        public CarregaDataGridRendimento_M lancamentoRendimentoSelecionado { get; set; }

        private void frmSelecionarLancamentoRendimento_Load(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void CarregaDataGrid(CarregaDataGridRendimento_MC dataGridRendimento_MC)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = dataGridRendimento_MC;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdRend", "DataReceb", "RendDesc", "Benef", "Origem", "NomePagto1", "ValPagto1", "NomePagto2", "ValPagto2", "NomePagto3", "ValPagto3", "ValorTotal", });
            formataGridView.DefinirCabecalhos(new List<string>() { "ID", "Data Receb.", "Detalhamento", "Beneficiário", "Origem", "1º Recebimento", " 1º Valor R$", "2º Recebimento ", "2º Valor R$", "3º Recebimento", "3º Valor R$", "Valor Total R$" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 50, 110, 163, 90, 90, 110, 105, 110, 105, 110, 105, 120 });
        }


        private void CarregaDados()
        {
            var lancamentoRendimento_N = new LancamentoRendimento_N(conexao);
            var dataGridRendimento_MC = new CarregaDataGridRendimento_MC();
            int codigoDigitado;
            int? codigoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                dataGridRendimento_MC = lancamentoRendimento_N.CarregaDataGridRendimento_MC(txtPesquisar.Text, codigoDigitado, Convert.ToInt32(chkListarTodos.CheckState));
                CarregaDataGrid(dataGridRendimento_MC);
            }
            else
            {
                dataGridRendimento_MC = lancamentoRendimento_N.CarregaDataGridRendimento_MC(txtPesquisar.Text, codigoNull, Convert.ToInt32(chkListarTodos.CheckState));
                CarregaDataGrid(dataGridRendimento_MC);
            }
        }

        //Utilizado quando outra tela acessa a Grid de despesa
        private void SelecaoRegistro(AcaoNaTela acaoNaTelaSelecionada)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            lancamentoRendimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as CarregaDataGridRendimento_M);
            frmLancamentoRendimento frmLancamentoRendimento = new frmLancamentoRendimento(acaoNaTelaSelecionada, lancamentoRendimentoSelecionado, conexao);
            DialogResult dialogResult = frmLancamentoRendimento.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                CarregaDados();
            }
        }

        //Utilizado para identificar a linha selecionada e carregar as informações para Alterar, Excluir e Consultar
        public void RegistroSelecionado(AcaoNaTela acaoNaTelaSelecionada)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            CarregaDataGridRendimento_M carregaDataGridRendimento = (dataGrid.SelectedRows[0].DataBoundItem as CarregaDataGridRendimento_M);

            frmLancamentoRendimento frmLancamentoRendimentoS = new frmLancamentoRendimento(acaoNaTelaSelecionada, carregaDataGridRendimento, conexao);
            DialogResult dialogResult = frmLancamentoRendimentoS.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                CarregaDados();
            }
        }

        private void Consultar()
        {
            RegistroSelecionado(AcaoNaTela.Consultar);
        }

        private void Alterar()
        {
            RegistroSelecionado(AcaoNaTela.Alterar);
        }

        private void Excluir()
        {
            RegistroSelecionado(AcaoNaTela.Excluir);
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            frmLancamentoRendimento lancamentoRendimento = new frmLancamentoRendimento(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = lancamentoRendimento.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                CarregaDados();
            }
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
            MFMessageBox.Show("Impressão não disponível!");
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {        
            //dataGrid.DataSource = new LancamentoRendimento_N(conexao).pesquisar(txtPesquisar.Text);

            int codigoDigitado;
            int? codigoNull = null;
            var lancamentoRendimento_N = new LancamentoRendimento_N(conexao);
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                dataGrid.DataSource = lancamentoRendimento_N.CarregaDataGridRendimento_MC(txtPesquisar.Text, codigoDigitado, Convert.ToInt32(chkListarTodos.CheckState));
            }
            else
            {
                dataGrid.DataSource = lancamentoRendimento_N.CarregaDataGridRendimento_MC(txtPesquisar.Text, codigoNull, Convert.ToInt32(chkListarTodos.CheckState));
            }
        }

        private void chkListarTodos_CheckedChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }
    }
}

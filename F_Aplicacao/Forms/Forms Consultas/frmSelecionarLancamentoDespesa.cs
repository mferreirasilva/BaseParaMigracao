using System;
using System.Collections.Generic;
using System.Windows.Forms;
using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using System.ComponentModel;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmSelecionarLancamentoDespesa : Form
    {
        public int codigo = 0;

        private ConexaoDados conexao;

        public frmSelecionarLancamentoDespesa(ConexaoDados cx)
        {
            this.conexao = cx;
            InitializeComponent();
        }

        public LancamentoDespesa lancamentoDespesaSelecionada { get; set; }
        //public frmSelecionarLancamentoDespesa()
        //{
        //    InitializeComponent();
        //}

        //private void Excluir()
        //{
        //    ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
        //    cx.Conectar();
        //    cx.IniciarTransacao();
        //    LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
        //    LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
        //    PagamentoDespesa_N pagamentoDespesa_N = new PagamentoDespesa_N(cx);
        //    lancamentoDespesa.IdDesp = Convert.ToInt32(txtCodigo.Text);
        //    lancamentoDespesa.IdPagto = Convert.ToInt32(txtIdPagto.Text);
        //    DialogResult = MFMessageBox.Show("Deseja Excluir o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //    if (DialogResult == System.Windows.Forms.DialogResult.Yes)
        //    {
        //        try
        //        {
        //            pagamentoDespesa_N.ExcluirPagto(lancamentoDespesa);
        //        }
        //        catch (Exception ex)
        //        {
        //            MFMessageBox.Show("Não foi possível Excluir Pagamento Despesa. Detalhes: " + lancamentoDespesa.IdDesp + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        try
        //        {
        //            lancamentoDespesa_N.Excluir(lancamentoDespesa.IdDesp);
        //            MFMessageBox.Show("Resgistro excluído! " + lancamentoDespesa.IdDesp, "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            cx.TerminarTransacao();
        //        }
        //        catch (Exception ex)
        //        {
        //            MFMessageBox.Show("Não foi possível Excluir o Lançamento da Despesa. Detalhes: " + "Código: " + lancamentoDespesa.IdDesp + "  " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            cx.CancelarTransacao();
        //            return;
        //        }

        //    }
        //}

        //Não esquecer de criar um carrega Grid retornando o registro que estava selecionado antes da alteração

        private void CarregaDataGrid(LancamentoDespesa_C lancamentoDespesa_C)
        {
            SortableBindingList<LancamentoDespesa> listaLancamentos = new SortableBindingList<LancamentoDespesa>(lancamentoDespesa_C);
            dataGrid.DataSource = null;
            dataGrid.DataSource = listaLancamentos;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdDesp", "DataDesp", "DataVenc", "DescDesp", "CatDesp", "DetDesp", "PagRel", "ValDesp", "ValDesc", "ValJuros", "ValPagto1", "NomPagto1", "ValPagto2", "NomPagto2", "ValPagto3", "NomPagto3", "ValTotal", "NomComp", "PagRecor", "NumRecor", "PagParc", "DataPagto", "UserLanc", "DataLanc", "UserAlt", "DataAlt" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Dt.Despesa", "Vencimento", "Despesa", "Categoria", "Descrição", "Pago", "Valor R$", "Desconto R$", "Juros R$", "1º Valor R$", "1º Pagamento", "2º Valor R$", "2º Pagamento", "3ª Valor R$", "3º Pagamento", "Total R$", "Comprador", "Recorrente", "Num. Recor.", "Parcelado", "Data Pagamento", "User Lanc", "Data Lanc", "User Alt", "Data Alt" });
            this.dataGrid.Columns[7].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[8].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[9].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[10].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[11].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[12].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[13].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[14].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[15].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[16].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[19].DefaultCellStyle.Format = "d";
            this.dataGrid.Columns[20].DefaultCellStyle.Format = "d";
            this.dataGrid.Columns[24].DefaultCellStyle.Format = "G";
            this.dataGrid.Columns[27].DefaultCellStyle.Format = "G";
            formataGridView.DefinirLarguraColunas(new List<int>() { 60, 110, 110, 150, 110, 300, 50, 90, 105, 90, 100, 130, 100, 125, 100, 125, 90, 90, 90, 90, 100, 145, 95, 130, 90, 130 });
            this.dataGrid.Sort(dataGrid.Columns[1], ListSortDirection.Descending);
        }

        private void CarregaDados()
        {
            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
           // LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
            PagamentoDespesa_A pagamentoDespesa_A = new PagamentoDespesa_A(cx);
            LancamentoDespesa_C lancamentoDespesa_C = new LancamentoDespesa_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;

             if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                lancamentoDespesa_C = pagamentoDespesa_A.Consultas(null, 0, codigoDigitado, descricaoNull, Convert.ToInt32(chkListarTodos.CheckState));
                CarregaDataGrid(lancamentoDespesa_C);
            }

            else
            {
                lancamentoDespesa_C = pagamentoDespesa_A.Consultas(null, 0, codigoNull, txtPesquisar.Text, Convert.ToInt32(chkListarTodos.CheckState));
                CarregaDataGrid(lancamentoDespesa_C);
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
            lancamentoDespesaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoDespesa);
            frmLancamentoDespesa frmLancamentoDespesa = new frmLancamentoDespesa(acaoNaTelaSelecionada, lancamentoDespesaSelecionada, conexao);
            DialogResult dialogResult = frmLancamentoDespesa.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                CarregaDados();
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
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir || acaoNaTelaSelecionada == AcaoNaTela.Replicar)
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

        private void btnnovo_Click(object sender, EventArgs e)
        {
            frmLancamentoDespesa lancamentoDespesa = new frmLancamentoDespesa(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = lancamentoDespesa.ShowDialog();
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
            SelecaoRegistro(AcaoNaTela.Excluir);
            //SelecaoExclusao();
        }

        private void btnCosultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            //SelecaoRegistro();
        }

        private void dataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //SelecaoRegistro();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            //CarregaDados();
            //if (!string.IsNullOrWhiteSpace(txtPesquisar.Text) && !string.IsNullOrEmpty(txtPesquisar.Text))
            //{
            //    chkListarTodos.Checked = false;
            //    chkListarTodos.Enabled = false;
            //}
            //else
            //{
            //    chkListarTodos.Enabled = true;
            //}
        }

        private void frmSelecionarLancamentoDespesa_Load(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void dataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.codigo = Convert.ToInt32(dataGrid.Rows[e.RowIndex].Cells[0].Value);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            frmImpExtrato f = new frmImpExtrato(conexao);
            f.ShowDialog();
        }

        private void btnReplicar_Click(object sender, EventArgs e)
        {
            RegistroSelecionado(AcaoNaTela.Replicar);
        }
    }
}

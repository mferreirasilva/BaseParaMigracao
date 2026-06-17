using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Consultas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace F_Aplicacao
{
    public partial class frmPainelLancamentoDespesa : Form
    {

        public int codigo = 0;

        private double valorDespPlan;

        private double valorTotalPlan;

        private double valorJurPlan;

        private double valorDescPlan;

        private ConexaoDados conexao;

        public frmPainelLancamentoDespesa(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        public LancamentoDespesa lancamentoDespesaSelecionada { get; set; }

        private void frmPainelLancamentoDespesa_Load(object sender, EventArgs e)
        {
            IniciarTela();
        }

        private void CarregaDataGridPaiel(LancamentoDespesa_C lancamentoDespesa_C)
        {
            SortableBindingList<LancamentoDespesa> listaLancamentos = new SortableBindingList<LancamentoDespesa>(lancamentoDespesa_C);
            dataGrid.DataSource = null;
            dataGrid.DataSource = listaLancamentos;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdDesp", "DataDesp", "DataVenc", "DescDesp", "CatDesp", "DetDesp", "PagRel", "ValDesp", "ValDesc", "ValJuros", "ValPagto1", "NomPagto1", "ValPagto2", "NomPagto2", "ValPagto3", "NomPagto3", "ValTotal", "NomComp", "PagRecor", "NumRecor", "PagParc", "DataPagto", "UserLanc", "DataLanc", "UserAlt", "DataAlt", "FaturaCartao"});
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Dt.Despesa", "Vencimento", "Despesa", "Categoria", "Descrição", "Pago", "Valor R$", "Desconto R$", "Juros R$", "1º Valor R$", "1º Pagamento", "2º Valor R$", "2º Pagamento", "3ª Valor R$", "3º Pagamento", "Total R$", "Comprador", "Recorrente", "Num. Recor.", "Parcelado", "Data Pagamento", "User Lanc", "Data Lanc", "User Alt", "Data Alt", "Fatura Cartão" });
            this.dataGrid.Columns[7].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[8].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[9].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[10].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[12].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[13].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[14].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[19].DefaultCellStyle.Format = "d";
            this.dataGrid.Columns[20].DefaultCellStyle.Format = "d";
            this.dataGrid.Columns[24].DefaultCellStyle.Format = "G";
            this.dataGrid.Columns[27].DefaultCellStyle.Format = "G";
            formataGridView.DefinirLarguraColunas(new List<int>() { 60, 110, 110, 150, 110, 300, 50, 90, 105, 90, 100, 130, 100, 125, 100, 125, 90, 90, 90, 90, 100, 145, 95, 130, 90, 130, 90, 150, 150,150 });
            this.dataGrid.Sort(dataGrid.Columns[2], ListSortDirection.Ascending);
        }

        private void LimparCampos()
        {
            PainelDespesa painelDespesa = new PainelDespesa();
            painelDespesa.MesVenc = Convert.ToString(DateTime.Now.Month.ToString());
            txtCodLanc.Clear();
            txtCodComp.Clear();
            txtCodCat.Clear();
            txtCodDesp.Clear();
            txtCodPagto.Clear();
            txtDescCat.Clear();
            txtDescDesp.Clear();
            txtDetDesp.Clear();
            txtDataIniDesp.Clear();
            txtDataFimDesp.Clear();
            txtDataIniVenc.Clear();
            txtDataFimVenc.Clear();
            txtDataIniPagto.Clear();
            txtDataFimPagto.Clear();
            txtContasPagar.Text = "R$ 0,00";
            cmbPagamento.SelectedIndex = 0;
            cmbRecorrencia.SelectedIndex = -1;
            cmbTipoPagto.SelectedIndex = 0;
            cmbComprador.SelectedIndex = -1;
            cmbFormaPagto.SelectedIndex = -1;
            cmbMesDesp.SelectedIndex = -1;
            ConverterMes(painelDespesa);
            cmbMesVenc.Text = painelDespesa.MesVenc;
            cmbAno.Text = Convert.ToString(DateTime.Now.Year.ToString());
            dataGrid.DataSource = null;
        }

        private void IniciarTela()
        {
            LimparCampos();
            PainelDespesa painelDespesa = new PainelDespesa();
            painelDespesa.MesVenc = Convert.ToString(DateTime.Now.Month.ToString());
            txtCodLanc.MaxLength = 6;
            txtCodComp.MaxLength = 6;
            txtCodCat.MaxLength = 6;
            txtCodDesp.MaxLength = 6;
            txtCodPagto.MaxLength = 6;
            txtDescCat.MaxLength = 40;
            txtDescDesp.MaxLength = 40;
            txtDetDesp.MaxLength = 40;
            txtDataIniDesp.MaxLength = 10;
            txtDataFimDesp.MaxLength = 10;
            txtDataIniVenc.MaxLength = 10;
            txtDataFimVenc.MaxLength = 10;
            txtDataIniPagto.MaxLength = 10;
            txtDataFimPagto.MaxLength = 10;
            CarregaComprador();
            ConverterMes(painelDespesa);
            //CarregaFormaPagamento();
            cmbPagamento.SelectedIndex = 0;
            cmbRecorrencia.SelectedIndex = -1;
            cmbTipoPagto.SelectedIndex = 0;
            cmbComprador.SelectedIndex = -1;
            cmbFormaPagto.SelectedIndex = -1;
            cmbMesVenc.Text = painelDespesa.MesVenc;
            cmbAno.Text = Convert.ToString(DateTime.Now.Year.ToString());
        }

        private void CarregaDadosPainel()
        {
            //ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            PagamentoDespesa_N pagamentoDespesa_N = new PagamentoDespesa_N(conexao);
            LancamentoDespesa_C lancamentoDespesa_C = new LancamentoDespesa_C();
            PainelDespesa painelDespesa = new PainelDespesa();
            int IdLanc = !string.IsNullOrEmpty(txtCodLanc.Text) ? Convert.ToInt32(txtCodLanc.Text) : 0;
            painelDespesa.IdDesp = IdLanc;


            int? IdComp;
            if (txtCodComp.Text != "")
            {
                IdComp = Convert.ToInt32(txtCodComp.Text);
                painelDespesa.CodComp = IdComp;
            }
            else
            {
                IdComp = null;
            }

            int? IdCat;
            if (txtCodCat.Text != "")
            {
                IdCat = Convert.ToInt32(txtCodCat.Text);
                painelDespesa.CodCat = IdCat;
            }
            else
            {
                IdCat = null;
            }

            int IdDesp;
            if (txtCodDesp.Text != "")
            {
                IdDesp = Convert.ToInt32(txtCodDesp.Text);
                painelDespesa.CodDesp = IdDesp;
            }
            else
            {
                IdDesp = 0;
            }

            int? IdPagto;
            if (txtCodPagto.Text != "")
            {
                IdPagto = Convert.ToInt32(txtCodPagto.Text);
                painelDespesa.CodPagto = IdPagto;
            }
            else
            {
                IdPagto = null;
            }

            string DescCat;
            if (txtDescCat.Text != "")
            {
                DescCat = txtDescCat.Text;
                painelDespesa.CatDesp = DescCat;
            }
            else
            {
                DescCat = null;
            }

            string DescDesp;
            if (txtDescDesp.Text != "")
            {
                DescDesp = txtDescDesp.Text;
                painelDespesa.DescDesp = DescDesp;
            }
            else
            {
                DescDesp = null;
            }

            string DescDet;
            if (txtDetDesp.Text != "")
            {
                DescDet = txtDetDesp.Text;
                painelDespesa.DetDesp = DescDet;
            }
            else
            {
                DescDet = null;
            }

            string ComboPagto;
            if (cmbPagamento.Text != "Todos")
            {
                ComboPagto = cmbPagamento.Text;
                painelDespesa.PagRel = ComboPagto;
                painelDespesa.ListarTodos = 1;
            }
            else
            {
                //ComboPagto = null;
                painelDespesa.ListarTodos = 0;
            }

            string ComboRecor;
            if (cmbRecorrencia.Text != "")
            {
                ComboRecor = cmbRecorrencia.Text;
                painelDespesa.PagRecor = ComboRecor;
            }
            else
            {
                ComboRecor = null;
            }

            string ComboTipoPagto;
            if (cmbTipoPagto.Text != "")
            {
                ComboTipoPagto = cmbTipoPagto.Text;
                painelDespesa.TipoPagto = ComboTipoPagto;
            }
            else
            {
                ComboTipoPagto = null;
            }

            string ComboComp;
            if (cmbComprador.Text != "")
            {
                ComboComp = cmbComprador.Text;
                painelDespesa.NomComp = ComboComp;
            }
            else
            {
                ComboComp = null;
            }

            int? ComForPagtoId;
#pragma warning disable CS0168 // A variável foi declarada, mas nunca foi usada
#pragma warning disable CS0168 // A variável foi declarada, mas nunca foi usada
            string ComboForPagto;
#pragma warning restore CS0168 // A variável foi declarada, mas nunca foi usada
#pragma warning restore CS0168 // A variável foi declarada, mas nunca foi usada
            if (cmbFormaPagto.Text != "")
            {
                ComForPagtoId = Convert.ToInt32(cmbFormaPagto.SelectedValue);
                //ComboForPagto = cmbTipoPagto.Text;
                //painelDespesa.NomePagto = ComboForPagto;
                painelDespesa.CodPagto = ComForPagtoId;
            }
            else
            {
                ComForPagtoId = null;
            }

            string ComboAno;
            if (cmbAno.Text != "")
            {
                ComboAno = cmbAno.Text;
                painelDespesa.AnoDesp = ComboAno;
            }
            else
            {
                ComboAno = null;
            }


            if (chkFaturaCartao.Checked == true)
            {

               painelDespesa.FaturaCartao = true;
            }
            else
            {
                painelDespesa.FaturaCartao = false;
            }

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            string ComboMesDespesa;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (!String.IsNullOrEmpty(cmbMesDesp.Text))
            {
                switch (cmbMesDesp.Text)
                {
                    case "Janeiro":
                        painelDespesa.MesDesp = "01";
                        break;
                    case "Fevereiro":
                        painelDespesa.MesDesp = "02";
                        break;
                    case "Março":
                        painelDespesa.MesDesp = "03";
                        break;
                    case "Abril":
                        painelDespesa.MesDesp = "04";
                        break;
                    case "Maio":
                        painelDespesa.MesDesp = "05";
                        break;
                    case "Junho":
                        painelDespesa.MesDesp = "06";
                        break;
                    case "Julho":
                        painelDespesa.MesDesp = "07";
                        break;
                    case "Agosto":
                        painelDespesa.MesDesp = "08";
                        break;
                    case "Setembro":
                        painelDespesa.MesDesp = "09";
                        break;
                    case "Outubro":
                        painelDespesa.MesDesp = "10";
                        break;
                    case "Novembro":
                        painelDespesa.MesDesp = "11";
                        break;
                    case "Dezembro":
                        painelDespesa.MesDesp = "12";
                        break;
                    default:
                        painelDespesa.MesDesp = Convert.ToString(DateTime.Now.Month.ToString());
                        break;
                }
            }
            else
            {
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
                ComboMesDespesa = null;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            }

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            string ComboMesVencimento;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (!String.IsNullOrEmpty(cmbMesVenc.Text))
            {
                switch (cmbMesVenc.Text)
                {
                    case "Janeiro":
                        painelDespesa.MesVenc = "01";
                        break;
                    case "Fevereiro":
                        painelDespesa.MesVenc = "02";
                        break;
                    case "Março":
                        painelDespesa.MesVenc = "03";
                        break;
                    case "Abril":
                        painelDespesa.MesVenc = "04";
                        break;
                    case "Maio":
                        painelDespesa.MesVenc = "05";
                        break;
                    case "Junho":
                        painelDespesa.MesVenc = "06";
                        break;
                    case "Julho":
                        painelDespesa.MesVenc = "07";
                        break;
                    case "Agosto":
                        painelDespesa.MesVenc = "08";
                        break;
                    case "Setembro":
                        painelDespesa.MesVenc = "09";
                        break;
                    case "Outubro":
                        painelDespesa.MesVenc = "10";
                        break;
                    case "Novembro":
                        painelDespesa.MesVenc = "11";
                        break;
                    case "Dezembro":
                        painelDespesa.MesVenc = "12";
                        break;
                    default:
                        painelDespesa.MesVenc = Convert.ToString(DateTime.Now.Month.ToString());
                        break;
                }
            }
            else
            {
                ComboMesVencimento = null;
            }

            DateTime? DataIniDesp;
            if (txtDataIniDesp.Text != "")
            {
                DataIniDesp = Convert.ToDateTime(txtDataIniDesp.Text);
                painelDespesa.DataIniDesp = DataIniDesp;
            }
            else
            {
                DataIniDesp = null;
            }

            DateTime? DataFimDesp;
            if (txtDataFimDesp.Text != "")
            {
                DataFimDesp = Convert.ToDateTime(txtDataFimDesp.Text);
                painelDespesa.DataFimDesp = DataFimDesp;
            }
            else
            {
                DataFimDesp = null;
            }

            DateTime? DataIniVenc;
            if (txtDataIniVenc.Text != "")
            {
                DataIniVenc = Convert.ToDateTime(txtDataIniVenc.Text);
                painelDespesa.DataIniVenc = DataIniVenc;
            }
            else
            {
                DataIniVenc = null;
            }

            DateTime? DataFimVenc;
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (txtDataFimVenc.Text != "")
            {
                DataFimVenc = Convert.ToDateTime(txtDataFimVenc.Text);
                painelDespesa.DataFimVenc = DataFimVenc;
            }
            else
            {
                DataFimVenc = null;
            }
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            DateTime? DataIniPagto;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (txtDataIniPagto.Text != "")
            {
                
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
//DataIniPagto = Convert.ToDateTime(txtDataIniPagto.Text);
                painelDespesa.DataIniPagto = Convert.ToDateTime(txtDataIniPagto.Text);
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            }
            else
            {
                DataIniPagto = null;
            }

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            DateTime? DataFimPagto;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (txtDataFimPagto.Text != "")
            {
                //DataFimPagto = Convert.ToDateTime(txtDataFimPagto.Text);
                painelDespesa.DataFimPagto = Convert.ToDateTime(txtDataFimPagto.Text);
            }
            else
            {
                DataFimPagto = null;
            }

            lancamentoDespesa_C = pagamentoDespesa_N.CarregaDadosPainelDespesa(painelDespesa);        
            CarregaDataGridPaiel(lancamentoDespesa_C);
        }

        private void CarregaComprador()
        {
            var lancamentoDespesa_N = new LancamentoDespesa_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbComprador.DataSource = lancamentoDespesa_N.CarregaComprador();
            cmbComprador.DisplayMember = "Nom_Comp";
            cmbComprador.ValueMember = "Cod_Comp";
            cmbFormaPagto.DataSource = lancamentoDespesa_N.CarregaFormaPagamento();
            cmbFormaPagto.DisplayMember = "Nom_Pagto";
            cmbFormaPagto.ValueMember = "Cod_Pagto";
       }
        private void ConverterMes(PainelDespesa painelDespesa)
        {
            if (painelDespesa.MesDesp == "1" || painelDespesa.MesVenc == "1")
            {
                painelDespesa.MesDesp = "Janeiro";
                painelDespesa.MesVenc = "Janeiro";
            }
            if (painelDespesa.MesDesp == "2" || painelDespesa.MesVenc == "2")
            {
                painelDespesa.MesDesp = "Fevereiro";
                painelDespesa.MesVenc = "Fevereiro";
            }
            if (painelDespesa.MesDesp == "3" || painelDespesa.MesVenc == "3")
            {
                painelDespesa.MesDesp = "Março";
                painelDespesa.MesVenc = "Março";
            }
            if (painelDespesa.MesDesp == "4" || painelDespesa.MesVenc == "4")
            {
                painelDespesa.MesDesp = "Abril";
                painelDespesa.MesVenc = "Abril";
            }
            if (painelDespesa.MesDesp == "5" || painelDespesa.MesVenc == "5")
            {
                painelDespesa.MesDesp = "Maio";
                painelDespesa.MesVenc = "Maio";
            }
            if (painelDespesa.MesDesp == "6" || painelDespesa.MesVenc == "6")
            {
                painelDespesa.MesDesp = "Junho";
                painelDespesa.MesVenc = "Junho";
            }
            if (painelDespesa.MesDesp == "7" || painelDespesa.MesVenc == "7")
            {
                painelDespesa.MesDesp = "Julho";
                painelDespesa.MesVenc = "Julho";
            }
            if (painelDespesa.MesDesp == "8" || painelDespesa.MesVenc == "8")
            {
                painelDespesa.MesDesp = "Agosto";
                painelDespesa.MesVenc = "Agosto";
            }
            if (painelDespesa.MesDesp == "9" || painelDespesa.MesVenc == "9")
            {
                painelDespesa.MesDesp = "Setembro";
                painelDespesa.MesVenc = "Setembro";
            }
            if (painelDespesa.MesDesp == "10" || painelDespesa.MesVenc == "10")
            {
                painelDespesa.MesDesp = "Outubro";
                painelDespesa.MesVenc = "Outubro";
            }
            if (painelDespesa.MesDesp == "11" || painelDespesa.MesVenc == "11")
            {
                painelDespesa.MesDesp = "Novembro";
                painelDespesa.MesVenc = "Novembro";
            }
            if (painelDespesa.MesDesp == "12" || painelDespesa.MesVenc == "12")
            {
                painelDespesa.MesDesp = "Dezembro";
                painelDespesa.MesVenc = "Dezembro";
            }
        }

        #region old
        //private void CarregaFormaPagamento()
        //{
        //    ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
        //    LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
        //    cmbTipoPagto.DataSource = lancamentoDespesa_N.CarregaFormaPagamento();
        //    cmbTipoPagto.DisplayMember = "Nom_Pagto";
        //    cmbTipoPagto.ValueMember = "Cod_Pagto";
        //} 
        #endregion


        private void CalcularDespesas()
        {
            //double dblContasNaoPagas = 0;
            //foreach (DataGridViewRow linha in dataGrid.Rows)
            //{
            //    dblContasNaoPagas += Convert.ToDouble(linha.Cells[7].Value);
            //    if (dblContasNaoPagas > 0)
            //    {
            //        txtContasPagar.Text = "R$" + " " + dblContasNaoPagas.ToString();
            //    }
            //    else
            //    {
            //        txtContasPagar.Text = "R$ 0,00";
            //    }
            //}
            double totalContas = 0;
            double totalDescontos = 0;
            double totalJuros = 0;
            double totalDesp = 0;
            Boolean faturaCartao;
            DateTime dataVencimento;
            DateTime dataValidacao = Convert.ToDateTime("31-05-2022");
            _ = new FormataMoeda();
            foreach (DataGridViewRow linha in dataGrid.Rows)
            {
                dataVencimento = Convert.ToDateTime(linha.Cells[2].Value);
                faturaCartao = Convert.ToBoolean(linha.Cells[53].Value);

                if (dataVencimento > dataValidacao)
                {
                    if (faturaCartao == false || (faturaCartao == true && cmbTipoPagto.SelectedIndex != 1))
                    {
                        totalDesp += Convert.ToDouble(linha.Cells[7].Value);
                        totalContas += Convert.ToDouble(linha.Cells[7].Value) - Convert.ToDouble(linha.Cells[8].Value) + Convert.ToDouble(linha.Cells[9].Value);
                        totalDescontos += Convert.ToDouble(linha.Cells[8].Value);
                        totalJuros += Convert.ToDouble(linha.Cells[9].Value);
                    }
                }
                else
                {
                    totalDesp += Convert.ToDouble(linha.Cells[7].Value);
                    totalContas += Convert.ToDouble(linha.Cells[7].Value) - Convert.ToDouble(linha.Cells[8].Value) + Convert.ToDouble(linha.Cells[9].Value);
                    totalDescontos += Convert.ToDouble(linha.Cells[8].Value);
                    totalJuros += Convert.ToDouble(linha.Cells[9].Value);
                }
  

                if (totalDesp > 0)
                {
                    valorDespPlan = totalDesp;
                    txtValTotDesp.Text = totalDesp.ToString();
                    FormataTextMoney.ToMoney(txtValTotDesp, "C2");
                }

                if (totalContas > 0)
                {
                    valorTotalPlan = totalContas;
                    txtContasPagar.Text = totalContas.ToString();
                    FormataTextMoney.ToMoney(txtContasPagar, "C2");
                }
                if (totalDescontos > 0)
                {
                    valorDescPlan = totalDescontos;
                    txtTotalDesc.Text = totalDescontos.ToString();
                    FormataTextMoney.ToMoney(txtTotalDesc, "C2");
                }
                if (totalJuros > 0)
                {
                    valorJurPlan = totalJuros;
                    txtTotalJuros.Text = totalJuros.ToString();
                    FormataTextMoney.ToMoney(txtTotalJuros, "C2");
                }
            }
            if (totalDesp == 0)
            {
                txtValTotDesp.Text = "R$ 0,00";
            }

            if (totalContas == 0)
            {
                txtContasPagar.Text = "R$ 0,00";
            }

            if (totalDescontos == 0)
            {
                txtTotalDesc.Text = "R$ 0,00";
            }

            if (totalJuros == 0)
            {
                txtTotalJuros.Text = "R$ 0,00";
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
                CarregaDadosPainel();
                CalcularDespesas();
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            if (txtDataFimDesp.Text != "" && txtDataIniDesp.Text != "")
            {
                if (Convert.ToDateTime(txtDataFimDesp.Text) < Convert.ToDateTime(txtDataIniDesp.Text))
                {
                    MFMessageBox.Show("Data final menor que Data Inicial", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDataFimDesp.Focus();
                    return;
                }
            }

            if (txtDataFimVenc.Text != "" && txtDataIniVenc.Text != "")
            {
                if (Convert.ToDateTime(txtDataFimVenc.Text) < Convert.ToDateTime(txtDataIniVenc.Text))
                {
                    MFMessageBox.Show("Data final menor que Data Inicial", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDataFimVenc.Focus();
                    return;
                }
            }

            if (txtDataFimPagto.Text != "" && txtDataIniPagto.Text != "")
            {
                if (Convert.ToDateTime(txtDataFimPagto.Text) < Convert.ToDateTime(txtDataIniPagto.Text))
                {
                    MFMessageBox.Show("Data final menor que Data Inicial", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDataFimPagto.Focus();
                    return;
                }
            }

            CarregaDadosPainel();
            CalcularDespesas();
        }

        private void GerarExcel()
        {
            Excel.Application app = new Excel.Application();
            Excel._Workbook worBook = app.Workbooks.Add(1);
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            Excel.Worksheet worksheet = null;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            object misValue = System.Reflection.Missing.Value;
            //worksheet = worBook.Sheets["Plan1"];
            worksheet = worBook.ActiveSheet;
            worksheet.Name = "Despesas";

            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = "Despesas";
            saveFileDialog.DefaultExt = ".xlsx";

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            int totalColumns = 0;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado

            if (dataGrid.RowCount != 0)
            {
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    frmMensagem mensagem = new frmMensagem();
                    var t = new Thread(mensagem.ShowDiag);
                    t.Start();
                    while (!mensagem.Started)
                    {
                        for (int i = 1; i < dataGrid.Columns.Count + 1; i++)
                        {
                            worksheet.Cells[1, i] = dataGrid.Columns[i - 1].HeaderText;
                        }

                        for (int i = 0; i < dataGrid.Rows.Count; i++)
                        {

                            for (int j = 0; j < dataGrid.Columns.Count; j++)
                            {
                                if (j == 1 || j == 2)
                                {
                                    DateTime data = Convert.ToDateTime(dataGrid.Rows[i].Cells[j].Value?.ToString());

                                    //worksheet.Cells[i + 2, j + 1] = data.ToShortDateString();
                                    //worksheet.Cells[i + 2, j + 1].NumberFormat = "dd/mm/aaaa";
                                    DateTime dataAlterada = new DateTime( data.Day + data.Month + data.Year);
                                    worksheet.Cells[i + 2, j + 1].NumberFormat = "dd/mm/aaaa";
                                    worksheet.Cells[i + 2, j + 1] = data;
                                }
                                if (j == 7 || j == 8 || j == 9 || j == 10 || j == 12 || j == 14 || j == 16)
                                {
                                    double valor = Convert.ToDouble(dataGrid.Rows[i].Cells[j].Value?.ToString());
                                    worksheet.Cells[i + 2, j + 1].NumberFormat = "#.###0,00";
                                    worksheet.Cells[i + 2, j + 1] = valor;
                                }
                                else
                                {
                                    worksheet.Cells[i + 2, j + 1] = dataGrid.Rows[i].Cells[j].Value?.ToString();
                                }

                                worksheet.get_Range("A:BF").EntireColumn.AutoFit();
                            }
                            if (dataGrid.Rows.Count == (i+1))
                            {
                                string totais = "Totais";
                                worksheet.Cells[i + 3, 4] = totais;
                                worksheet.Rows[(i + 3)].Font.Bold = true;

                                worksheet.Cells[i + 3, 8 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 8] = valorDespPlan;

                                worksheet.Cells[i + 3, 9 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 9] = valorDescPlan;

                                worksheet.Cells[i + 3, 10 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 10] = valorJurPlan;

                                worksheet.Cells[i + 3, 17 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 17] = valorTotalPlan;

                            }
                        }

            
                        worBook.SaveAs(saveFileDialog.FileName, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

                        //worBook.SaveAs();
                        worBook.Close(true, misValue, misValue);
                        try
                        {
                            t.Abort();
                        }
                        catch (Exception)
                        {

                            throw;
                        }
                    }
                }
                else
                {
                    return;
                }
                app.Quit();
                MFMessageBox.Show("Exportação finalizada", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MFMessageBox.Show("Sem dados para exportar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void txtData(object sender, KeyPressEventArgs e, TextBox txt)
        {
            if (Char.IsNumber(e.KeyChar) == true)
            {
                switch (txt.TextLength)
                {
                    case 0:
                        txt.Text = "";
                        break;
                    case 2:
                        txt.Text = txt.Text + "/";
                        txt.SelectionStart = 4;
                        break;
                    case 5:
                        txt.Text = txt.Text + "/";
                        txt.SelectionStart = 9;
                        break;
                }
            }
            if (Char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static bool IsDate(Object obj)
        {
            string strDate = obj.ToString();
            try
            {
                DateTime dt = DateTime.Parse(strDate);
                if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
                    return true;
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void txtValidaData(TextBox txt)
        {
            if (txt.Text != "")
            {
                if (IsDate(txt.Text) == false)
                {
                    MFMessageBox.Show("Data Inválida, informe uma data Válida! ");
                    txt.Focus();
                }
                return;
            }
            else
            {
                return;
            }

        }

        private void txtNumeros(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCodLanc_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNumeros(sender, e);
        }

        private void txtCodComp_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNumeros(sender, e);

        }

        private void txtCodCat_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNumeros(sender, e);
        }

        private void txtCodDesp_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNumeros(sender, e);
        }

        private void txtCodPagto_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNumeros(sender, e);
        }

        private void txtDataIniDesp_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataIniDesp);
        }

        private void txtDataFimDesp_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataFimDesp);
        }

        private void txtDataIniVenc_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataIniVenc);
        }

        private void txtDataFimVenc_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataFimVenc);
        }

        private void txtDataIniPagto_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataIniPagto);
        }

        private void txtDataFimPagto_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataFimPagto);
        }

        private void txtDataIniDesp_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataIniDesp);
        }

        private void txtDataFimDesp_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataFimDesp);
        }

        private void txtDataIniVenc_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataIniVenc);
        }

        private void txtDataFimVenc_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataFimVenc);
        }

        private void txtDataIniPagto_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataIniPagto);
        }

        private void txtDataFimPagto_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataFimPagto);
        }

        private void dataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            RegistroSelecionado(AcaoNaTela.Alterar);
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            frmLancamentoDespesa lancamentoDespesa = new frmLancamentoDespesa(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = lancamentoDespesa.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                CarregaDadosPainel();
                CalcularDespesas();
            }
        }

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
                CarregaDadosPainel();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            SelecaoRegistro(AcaoNaTela.Excluir);

            CarregaDadosPainel();
            CalcularDespesas();

        }

        private void txtCodPagto_TextChanged(object sender, EventArgs e)
        {
            //frmSelecionarFormaPagto selecionarFormaPagto = new frmSelecionarFormaPagto(AcaoNaTela.Consultar, conexao);
            //selecionarFormaPagto.ShowDialog();
            //selecionarFormaPagto.Dispose();
        }
        //private void cmbPagamento_Leave(object sender, EventArgs e)
        //{
        //    if (cmbTipoPagto.SelectedIndex != 1)
        //    {
        //        cmbTipoPagto.Enabled = true;
        //    }
        //}

        private void cmbPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPagamento.SelectedIndex > 0 )
            {
                cmbTipoPagto.Enabled = true;
            }
            else
            {
                cmbTipoPagto.Enabled = false;
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            GerarExcel();
        }
    }
}

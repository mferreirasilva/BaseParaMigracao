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

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmConsultaValoresTipoDesp : Form
    {
        private ConexaoDados conexao;
        public frmConsultaValoresTipoDesp(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void frmConsultaValoresTipoDesp_Load(object sender, EventArgs e)
        {
            IniciarTela();
        }
        private void IniciarTela()
        {
            LimparCampos();
            Painel_Tipo_Desp painelTipoDesp = new Painel_Tipo_Desp();
            painelTipoDesp.CodMesTipoDesp = Convert.ToString(DateTime.Now.Month.ToString());
            CarregaTipoDesp();
            ConverterMes(painelTipoDesp);
            var anoAtual = DateTime.Now.Year.ToString();
            //CarregaFormaPagamento();
            cmbTipoDesp.SelectedIndex = -1;
            cmbMes.Text = painelTipoDesp.CodMesTipoDesp;
            cmbAno.Text = anoAtual;
            cmbTipoPagto.SelectedIndex = 3;
        }

        private void LimparCampos()
        {
            Painel_Tipo_Desp painelTipoDesp = new Painel_Tipo_Desp();
            painelTipoDesp.CodMesTipoDesp = Convert.ToString(DateTime.Now.Month.ToString());
            cmbTipoDesp.SelectedIndex = -1;
            cmbMes.SelectedIndex = -1;
            ConverterMes(painelTipoDesp);
            var anoAtual = DateTime.Now.Year.ToString();
            cmbMes.Text = painelTipoDesp.CodMesTipoDesp;
            cmbAno.Text = Convert.ToString(DateTime.Now.Year.ToString());
            cmbPagtoRel.SelectedIndex = -1;
            txtValTotDesp.Text = "R$ 0,00";
            txtValTotMeta.Text = "R$ 0,00";
            dataGrid.DataSource = null;
            cmbTipoPagto.SelectedIndex = 3;
        }

        private void CarregaDataGridPainel(Painel_Tipo_Desp_C painelTipoDesp_C)
        {
            SortableBindingList<Painel_Tipo_Desp> listaLancamentos = new SortableBindingList<Painel_Tipo_Desp>(painelTipoDesp_C);
            dataGrid.DataSource = null;
            dataGrid.DataSource = listaLancamentos;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "TipoDesp", "TipoDespDesc","AnoTipoDesp", "DescMesTipoDesp", "ValorMeta", "ValorTipoDesp", "PerTipoDesp", "PerTipoDespRel" });
            //formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Tipo Despesa", "% Previsto", "Ano",  "Mês",  "Consumo", "Valor Meta", "% Realizado" });
   
            dataGrid.Columns["TipoDesp"].DisplayIndex = 0;
            dataGrid.Columns["TipoDesp"].HeaderText = "Código";
            dataGrid.Columns["TipoDespDesc"].DisplayIndex = 1;
            dataGrid.Columns["TipoDespDesc"].HeaderText = "Tipo Despesa";
            dataGrid.Columns["AnoTipoDesp"].DisplayIndex = 2;
            dataGrid.Columns["AnoTipoDesp"].HeaderText = "Ano";
            dataGrid.Columns["DescMesTipoDesp"].DisplayIndex = 3;
            dataGrid.Columns["DescMesTipoDesp"].HeaderText = "Mês";
            dataGrid.Columns["ValorMeta"].DisplayIndex = 4;
            dataGrid.Columns["ValorMeta"].HeaderText = "Valor Meta";
            dataGrid.Columns["ValorTipoDesp"].DisplayIndex = 5;
            dataGrid.Columns["ValorTipoDesp"].HeaderText = "Consumo";
            dataGrid.Columns["PerTipoDesp"].DisplayIndex = 6;
            dataGrid.Columns["PerTipoDesp"].HeaderText = "% Previsto";
            dataGrid.Columns["PerTipoDespRel"].DisplayIndex = 7;
            dataGrid.Columns["PerTipoDespRel"].HeaderText = "% Realizado";

            this.dataGrid.Columns[4].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[5].DefaultCellStyle.Format = "c2";
            //this.dataGrid.Columns[8].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[7].DefaultCellStyle.Format = "n2";
            this.dataGrid.Columns[8].DefaultCellStyle.Format = "n2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 70, 213, 60, 90, 135, 135, 120, 115 });
            //this.dataGrid.Sort(dataGrid.Columns[0], ListSortDirection.Ascending);
        }

        private void CarregaDadosPainel()
        {
            //ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            /*
             ##### TipoPagto #######
                0 - Cartão
                1 - Fatura Cartão
                2 - Outros
                3 - Outros C / Cartão
                4 - Outros C / Fartura
                5 - Todos
             */

            Tipo_Despesa_N tipo_Despesa_N = new Tipo_Despesa_N(conexao);
            Painel_Tipo_Desp_C painelTipoDespesa_C = new Painel_Tipo_Desp_C();
            Painel_Tipo_Desp painelTipoDespesa = new Painel_Tipo_Desp();

            painelTipoDespesa.TipoDesp = cmbTipoDesp.SelectedValue?.ToString();
            painelTipoDespesa.PagRel = cmbPagtoRel.Text;
           
            string ComboAnoDesp;
            if (cmbAno.Text != "")
            {
                ComboAnoDesp = cmbAno.Text;
                painelTipoDespesa.AnoTipoDesp = ComboAnoDesp;
            }
            else
            {
             MFMessageBox.Show(" Obrigatório o preenchimento do ano.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }


#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            string ComboMesDesp;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (!String.IsNullOrEmpty(cmbMes.Text))
            {
                switch (cmbMes.Text)
                {
                    case "Janeiro":
                        painelTipoDespesa.CodMesTipoDesp = "01";
                        break;
                    case "Fevereiro":
                        painelTipoDespesa.CodMesTipoDesp = "02";
                        break;
                    case "Março":
                        painelTipoDespesa.CodMesTipoDesp = "03";
                        break;
                    case "Abril":
                        painelTipoDespesa.CodMesTipoDesp = "04";
                        break;
                    case "Maio":
                        painelTipoDespesa.CodMesTipoDesp = "05";
                        break;
                    case "Junho":
                        painelTipoDespesa.CodMesTipoDesp = "06";
                        break;
                    case "Julho":
                        painelTipoDespesa.CodMesTipoDesp = "07";
                        break;
                    case "Agosto":
                        painelTipoDespesa.CodMesTipoDesp = "08";
                        break;
                    case "Setembro":
                        painelTipoDespesa.CodMesTipoDesp = "09";
                        break;
                    case "Outubro":
                        painelTipoDespesa.CodMesTipoDesp = "10";
                        break;
                    case "Novembro":
                        painelTipoDespesa.CodMesTipoDesp = "11";
                        break;
                    case "Dezembro":
                        painelTipoDespesa.CodMesTipoDesp = "12";
                        break;
                    default:
                        painelTipoDespesa.CodMesTipoDesp = "0";
                        break;
                }
            }
            else
            {
                ComboMesDesp = null;
            }


            if (cmbTipoPagto.SelectedIndex >= 0)
            {
                painelTipoDespesa.TipoPagto = Convert.ToString(cmbTipoPagto.SelectedIndex);
            }
            else
            {
                painelTipoDespesa.TipoPagto = "3";
            }

            painelTipoDespesa_C = tipo_Despesa_N.CarregaTipoDespMes(painelTipoDespesa);
            double valorCosumoMes = 0;
            double valorCosumoAno = 0;
            double valorMeta = 0;

            if (cmbMes.Text != "" && cmbMes.Text != "Todos")
            {
                foreach (var item in painelTipoDespesa_C)
                {
                    valorCosumoMes = item.ConsumoMes;
                }

                txtValTotDesp.Text = valorCosumoMes.ToString();
            }
            else
            {
                foreach (var item in painelTipoDespesa_C)
                {
                    valorCosumoAno += item.ValorTipoDesp;
                }

                txtValTotDesp.Text = valorCosumoAno.ToString();
            }

            foreach (var meta in painelTipoDespesa_C)
            {
                valorMeta += meta.ValorMeta;
            }

            txtValTotMeta.Text = valorMeta.ToString();
            FormataTextMoney.ToMoney(txtValTotDesp, "C2");
            FormataTextMoney.ToMoney(txtValTotMeta, "C2");
            CarregaDataGridPainel(painelTipoDespesa_C);
        }

        private void ConverterMes(Painel_Tipo_Desp painelTipoDesp)
        {
            if (painelTipoDesp.CodMesTipoDesp == "1")
            {
                painelTipoDesp.DescMesTipoDesp = "Janeiro";
            }
            if (painelTipoDesp.CodMesTipoDesp == "2")
            {
                painelTipoDesp.CodMesTipoDesp = "Fevereiro";
            }
            if (painelTipoDesp.CodMesTipoDesp == "3")
            {
                painelTipoDesp.CodMesTipoDesp = "Março";
            }
            if (painelTipoDesp.CodMesTipoDesp == "4")
            {
                painelTipoDesp.CodMesTipoDesp = "Abril";
            }
            if (painelTipoDesp.CodMesTipoDesp == "5")
            {
                painelTipoDesp.CodMesTipoDesp = "Maio";
            }
            if (painelTipoDesp.CodMesTipoDesp == "6")
            {
                painelTipoDesp.CodMesTipoDesp = "Junho";
            }
            if (painelTipoDesp.CodMesTipoDesp == "7")
            {
                painelTipoDesp.CodMesTipoDesp = "Julho";
            }
            if (painelTipoDesp.CodMesTipoDesp == "8")
            {
                painelTipoDesp.DescMesTipoDesp = "Agosto";
            }
            if (painelTipoDesp.CodMesTipoDesp == "9")
            {
                painelTipoDesp.DescMesTipoDesp = "Setembro";
            }
            if (painelTipoDesp.CodMesTipoDesp == "10")
            {
                painelTipoDesp.DescMesTipoDesp = "Outubro";
            }
            if (painelTipoDesp.CodMesTipoDesp == "11")
            {
                painelTipoDesp.DescMesTipoDesp = "Novembro";
            }
            if (painelTipoDesp.CodMesTipoDesp == "12")
            {
                painelTipoDesp.DescMesTipoDesp = "Dezembro";
            }
        }

        private void CarregaTipoDesp()
        {
            var despesa_N = new Despesa_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbTipoDesp.DataSource = despesa_N.CarregaTipoDespesa();
            cmbTipoDesp.DisplayMember = "Desc_Tipo_Desp";
            cmbTipoDesp.ValueMember = "Cod_Tipo_Desp";
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregaDadosPainel();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnTipoDespesa_Click(object sender, EventArgs e)
        {
            frmSelecionarTipoDespesa selecionarTipoDespesa = new frmSelecionarTipoDespesa(AcaoNaTela.Consultar, conexao);
            selecionarTipoDespesa.Show();
        }

        private void btnDespesa_Click(object sender, EventArgs e)
        {
            frmSelecionarDespesa selecionarDespesa = new frmSelecionarDespesa(AcaoNaTela.Consultar, conexao) ;
            selecionarDespesa.Show();
        }

    }
}

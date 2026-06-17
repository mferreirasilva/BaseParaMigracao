using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmPainelMeta : Form
    {
        private ConexaoDados conexao;

        private double totalContas = 0;
        private double valorMeta = 0;
        private double saldoMeta = 0;

        public frmPainelMeta(ConexaoDados cx)
        {
            InitializeComponent();
            CarregarTela();
            //CarregaDadosPainel();
            this.conexao = cx;

        }

        public void CarregarTela()
        {
            Painel_Meta painelMeta = new Painel_Meta();
            var anoAtual = DateTime.Now.Year.ToString();
            painelMeta.MesVencto = Convert.ToString(DateTime.Now.Month.ToString());
            painelMeta.MesDesp = "Todos"; //Todos os meses
            ConverterMes(painelMeta);
            ConverterMesDesp(painelMeta);
            CarregaTipoDesp();
            cmbAno.Text = anoAtual;
            cmbMes.Text = painelMeta.MesVencto;
            cmbMesDesp.Text = painelMeta.MesDesp;
            cmbStatusCat.SelectedIndex = 1;
            cmbTipoPagto.SelectedIndex = 5;
            cmbTipoDesp.SelectedIndex = -1;
            CarregaEmpresa();
            cmbEmprPad.Text = frmLogin.AbrevEmprLogada;
            cmbEmprPad.SelectedValue = frmLogin.CodEmprLogada;

            if (frmLogin.CodPerfilLogado == 0)
            {
                cmbEmprPad.Enabled = false;
                cmbEmprPad.BackColor = Color.White;
            }

            txtMeta.Text = "R$ 0,00";
            txtConsumoMeta.Text = "R$ 0,00";
            txtSaldoMeta.Text = "R$ 0,00";
            cmbSituacao.SelectedIndex = 5;
            //CarregaDadosPainel();
        }
        private void CarregaDadosPainel()
        {
            Painel_Meta_N painelMeta_N = new Painel_Meta_N(conexao);
            var lancamentoDespesa_N = new LancamentoDespesa_N(conexao);
            Painel_Meta_C painelMeta_C = new Painel_Meta_C();
            Painel_Meta painelMeta = new Painel_Meta();
            painelMeta.ListarTodos = 0;
            _ = new FormataMoeda();
            /*
             #### SituacaMeta #####
                0 - Acima
                1 - Abaixo
                2 - Igual
                3 - Sem Consumo
                4 - Todos
                5 - Com Consumo

            ##### TipoPagto #######
                0 - Cartão
                1 - Fatura Cartão
                2 - Outros
                3 - Outros C/ Cartão
                4 - Outros C/ Fartura
                5 - Todos
             
             */

            if (cmbSituacao.SelectedIndex >= 0)
            {
                painelMeta.Situacaometa = Convert.ToString(cmbSituacao.SelectedIndex);
            }
            else
            {
                painelMeta.Situacaometa = "4";
            }

            if (cmbStatusCat.SelectedIndex >= 0)
            {
                painelMeta.StatusCat = Convert.ToString(cmbStatusCat.SelectedIndex);
            }
            else
            {
                painelMeta.StatusCat = Convert.ToString(2);
            }

            if (cmbTipoPagto.SelectedIndex >= 0)
            {
                painelMeta.TipoPagto = Convert.ToString(cmbTipoPagto.SelectedIndex);
            }
            else
            {
                painelMeta.TipoPagto = "5";
            }

            painelMeta.CodEmpr = Convert.ToInt32(cmbEmprPad.SelectedValue?.ToString());

            painelMeta.TipoDesp = Convert.ToInt32(cmbTipoDesp.SelectedValue?.ToString());

            int? IdCat;
            if (txtCodCat.Text != "")
            {
                IdCat = Convert.ToInt32(txtCodCat.Text);
                painelMeta.CodCat = IdCat;
            }
            else
            {
                IdCat = null;
            }

            if (ValidaDados() == true)
            {
                return;
            }
            else
            {
                string AnoDesp;
                AnoDesp = cmbAno.Text;
                painelMeta.AnoDesp = AnoDesp;
            }

            if (!String.IsNullOrEmpty(cmbMesDesp.Text))
            {
                switch (cmbMesDesp.Text)
                {
                    case "Janeiro":
                        painelMeta.MesDesp = "01";
                        break;
                    case "Fevereiro":
                        painelMeta.MesDesp = "02";
                        break;
                    case "Março":
                        painelMeta.MesDesp = "03";
                        break;
                    case "Abril":
                        painelMeta.MesDesp = "04";
                        break;
                    case "Maio":
                        painelMeta.MesDesp = "05";
                        break;
                    case "Junho":
                        painelMeta.MesDesp = "06";
                        break;
                    case "Julho":
                        painelMeta.MesDesp = "07";
                        break;
                    case "Agosto":
                        painelMeta.MesDesp = "08";
                        break;
                    case "Setembro":
                        painelMeta.MesDesp = "09";
                        break;
                    case "Outubro":
                        painelMeta.MesDesp = "10";
                        break;
                    case "Novembro":
                        painelMeta.MesDesp = "11";
                        break;
                    case "Dezembro":
                        painelMeta.MesDesp = "12";
                        break;
                    case "Todos":
                        painelMeta.MesDesp = "";
                        break;

                }
            }

            if (!String.IsNullOrEmpty(cmbMes.Text))
            {
                switch (cmbMes.Text)
                {
                    case "Janeiro":
                        painelMeta.MesVencto = "01";
                        break;
                    case "Fevereiro":
                        painelMeta.MesVencto = "02";
                        break;
                    case "Março":
                        painelMeta.MesVencto = "03";
                        break;
                    case "Abril":
                        painelMeta.MesVencto = "04";
                        break;
                    case "Maio":
                        painelMeta.MesVencto = "05";
                        break;
                    case "Junho":
                        painelMeta.MesVencto = "06";
                        break;
                    case "Julho":
                        painelMeta.MesVencto = "07";
                        break;
                    case "Agosto":
                        painelMeta.MesVencto = "08";
                        break;
                    case "Setembro":
                        painelMeta.MesVencto = "09";
                        break;
                    case "Outubro":
                        painelMeta.MesVencto = "10";
                        break;
                    case "Novembro":
                        painelMeta.MesVencto = "11";
                        break;
                    case "Dezembro":
                        painelMeta.MesVencto = "12";
                        break;
                    case "Todos":
                        painelMeta.ListarTodos = 1;
                        break;
                    default:
                        painelMeta.ListarTodos = 1;
                        break;
                }
            }

            painelMeta_C = painelMeta_N.CarregaDadosPainelMeta(painelMeta);

            CarregaDataGridPainel(painelMeta_C);
            CalcularDespesas();
        }

        private void ConverterMes(Painel_Meta painelMeta)
        {
            if (painelMeta.MesVencto == "1")
            {
                painelMeta.MesVencto = "Janeiro";
            }
            if (painelMeta.MesVencto == "2")
            {
                painelMeta.MesVencto = "Fevereiro";
            }
            if (painelMeta.MesVencto == "3")
            {
                painelMeta.MesVencto = "Março";
            }
            if (painelMeta.MesVencto == "4")
            {
                painelMeta.MesVencto = "Abril";
            }
            if (painelMeta.MesVencto == "5")
            {
                painelMeta.MesVencto = "Maio";
            }
            if (painelMeta.MesVencto == "6")
            {
                painelMeta.MesVencto = "Junho";
            }
            if (painelMeta.MesVencto == "7")
            {
                painelMeta.MesVencto = "Julho";
            }
            if (painelMeta.MesVencto == "8")
            {
                painelMeta.MesVencto = "Agosto";
            }
            if (painelMeta.MesVencto == "9")
            {
                painelMeta.MesVencto = "Setembro";
            }
            if (painelMeta.MesVencto == "10")
            {
                painelMeta.MesVencto = "Outubro";
            }
            if (painelMeta.MesVencto == "11")
            {
                painelMeta.MesVencto = "Novembro";
            }
            if (painelMeta.MesVencto == "12")
            {
                painelMeta.MesVencto = "Dezembro";
            }
        }

        private void ConverterMesDesp(Painel_Meta painelMeta)
        {
            if (painelMeta.MesDesp == "1")
            {
                painelMeta.MesDesp = "Janeiro";
            }
            if (painelMeta.MesDesp == "2")
            {
                painelMeta.MesDesp = "Fevereiro";
            }
            if (painelMeta.MesDesp == "3")
            {
                painelMeta.MesDesp = "Março";
            }
            if (painelMeta.MesDesp == "4")
            {
                painelMeta.MesDesp = "Abril";
            }
            if (painelMeta.MesDesp == "5")
            {
                painelMeta.MesDesp = "Maio";
            }
            if (painelMeta.MesDesp == "6")
            {
                painelMeta.MesDesp = "Junho";
            }
            if (painelMeta.MesDesp == "7")
            {
                painelMeta.MesDesp = "Julho";
            }
            if (painelMeta.MesDesp == "8")
            {
                painelMeta.MesDesp = "Agosto";
            }
            if (painelMeta.MesDesp == "9")
            {
                painelMeta.MesDesp = "Setembro";
            }
            if (painelMeta.MesDesp == "10")
            {
                painelMeta.MesDesp = "Outubro";
            }
            if (painelMeta.MesDesp == "11")
            {
                painelMeta.MesDesp = "Novembro";
            }
            if (painelMeta.MesDesp == "12")
            {
                painelMeta.MesDesp = "Dezembro";
            }
        }

        private void CarregaDataGridPainel(Painel_Meta_C painelMeta_C)
        {
            SortableBindingList<Painel_Meta> listaMetas = new SortableBindingList<Painel_Meta>(painelMeta_C);
            dataGrid.DataSource = null;
            dataGrid.DataSource = listaMetas;
            FormataGridView formataGridView = new FormataGridView(dataGrid);

            formataGridView.DefinirVisibilidade(new List<string>() { "CodCat", "Categoria", "ConsumoMeta", "ValorMeta", "SaldoMeta", "MesVencto", "StatusCat", "TipoPagto" });
            dataGrid.Columns["CodCat"].DisplayIndex = 0;
            dataGrid.Columns["CodCat"].HeaderText = "Código";
            dataGrid.Columns["Categoria"].DisplayIndex = 1;
            dataGrid.Columns["Categoria"].HeaderText = "Categoria";
            dataGrid.Columns["ConsumoMeta"].DisplayIndex = 2;
            dataGrid.Columns["ConsumoMeta"].HeaderText = "Consumo Meta";
            dataGrid.Columns["ValorMeta"].DisplayIndex = 3;
            dataGrid.Columns["ValorMeta"].HeaderText = "Valor Meta";
            dataGrid.Columns["SaldoMeta"].DisplayIndex = 4;
            dataGrid.Columns["SaldoMeta"].HeaderText = "Saldo Meta";
            dataGrid.Columns["MesVencto"].DisplayIndex = 5;
            dataGrid.Columns["MesVencto"].HeaderText = "Mês Meta";
            dataGrid.Columns["StatusCat"].DisplayIndex = 6;
            dataGrid.Columns["StatusCat"].HeaderText = "Cat. Ativa";
            dataGrid.Columns["TipoPagto"].DisplayIndex = 7;
            dataGrid.Columns["TipoPagto"].HeaderText = "Tipo Pagto";
            this.dataGrid.Columns[2].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[3].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[4].DefaultCellStyle.Format = "c2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 90, 260, 150, 150, 150, 100, 100, 200 });
            //this.dataGrid.Sort(dataGrid.Columns[30], ListSortDirection.Ascending);
            dataGrid.Columns.Remove("AnoDesp");
            dataGrid.Columns.Remove("TipoPagto");
            dataGrid.Columns.Remove("ListarTodos");
            dataGrid.Columns.Remove("MesDesp");
        }

        private void CalcularDespesas()
        {
            //double totalContas = 0;
            //double valorMeta = 0;
            //double saldoMeta = 0;
            totalContas = 0;
            valorMeta = 0;
            saldoMeta = 0;
            _ = new FormataMoeda();

            txtMeta.Text = "R$ 0,00";
            txtConsumoMeta.Text = "R$ 0,00";
            txtSaldoMeta.Text = "R$ 0,00";

            foreach (DataGridViewRow linha in dataGrid.Rows)
            {
                totalContas += Convert.ToDouble(linha.Cells[2].Value);
                if (totalContas > 0)
                {
                    txtConsumoMeta.Text = totalContas.ToString();
                    FormataTextMoney.ToMoney(txtConsumoMeta, "C2");
                }

                valorMeta += Convert.ToDouble(linha.Cells[3].Value);
                if (valorMeta > 0)
                {
                    txtMeta.Text = valorMeta.ToString();
                    FormataTextMoney.ToMoney(txtMeta, "C2");
                }
            }

            saldoMeta = valorMeta - totalContas;
            txtSaldoMeta.Text = saldoMeta.ToString();


            if (txtSaldoMeta.Text != "R$ 0,00")
            {
                FormataTextMoney.ToMoney(txtSaldoMeta, "C2");
                if (saldoMeta < 0)
                {
                    txtSaldoMeta.ForeColor = Color.Red;
                }
                else if (saldoMeta > 0)
                {
                    txtSaldoMeta.ForeColor = Color.Green;
                }
                else if (saldoMeta == 0)
                {
                    txtSaldoMeta.ForeColor = Color.Black;
                }
            }
            else
            {
                txtSaldoMeta.ForeColor = Color.Black;
            }

            //saldoMeta = valorMeta - totalContas;
            //txtSaldoMeta.Text = saldoMeta.ToString();

            //if (valorMeta > 0)
            //{
            //    FormataTextMoney.ToMoney(txtMeta, "C2");
            //}
            //else
            //{
            //    txtMeta.Text = "R$ 0,00";

            //}

            //if (saldoMeta > 0)
            //{
            //    FormataTextMoney.ToMoney(txtSaldoMeta, "C2");
            //}
            //else if (saldoMeta == 0)
            //{
            //    txtSaldoMeta.Text = "R$ 0,00";
            //}

            //if (saldoMeta < 0)
            //{
            //    FormataTextMoney.ToMoney(txtSaldoMeta, "C2");
            //    txtSaldoMeta.ForeColor = Color.Red;
            //}

            //if (totalContas > 0)
            //{
            //    FormataTextMoney.ToMoney(txtConsumoMeta, "C2");
            //}
            //else
            //{
            //    txtConsumoMeta.Text = "R$ 0,00";
            //}

        }

        private void PesquisaCategoria()
        {
            FrmSelecionarCategoria selecionarCategoria = new FrmSelecionarCategoria(AcaoNaTela.Null, conexao);
            selecionarCategoria.btnAlterar.Visible = false;
            selecionarCategoria.btnCosultar.Visible = false;
            selecionarCategoria.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            selecionarCategoria.btnImprimir.Visible = false;
            DialogResult resultado = selecionarCategoria.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                Categoria categoriaSelecao;
                int id = selecionarCategoria.categoriaSelecionada.IdCat;
                txtCodCat.Text = id.ToString();
                txtCategoria.Text = selecionarCategoria.categoriaSelecionada.Descricao;
                categoriaSelecao = selecionarCategoria.categoriaSelecionada;

            }
        }

        private bool ValidaDados()
        {
            if (cmbAno.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Ano.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbAno.Focus();
                return true;
            }
            return false;
        }

        private void CarregaEmpresa()
        {
            var usuario_N = new Usuario_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbEmprPad.DataSource = usuario_N.CarregaEmpresa();
            cmbEmprPad.DisplayMember = "Abrev_Empr";
            cmbEmprPad.ValueMember = "Cod_Empr";
        }

        private void CarregaTipoDesp()
        {
            var despesa_N = new Despesa_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbTipoDesp.DataSource = despesa_N.CarregaTipoDespesa();
            cmbTipoDesp.DisplayMember = "Desc_Tipo_Desp";
            cmbTipoDesp.ValueMember = "Cod_Tipo_Desp";
        }

        private void LimparFiltros()
        {
            txtCodCat.Clear();
            txtCategoria.Clear();
            Painel_Meta painel_Meta = new Painel_Meta();
            painel_Meta.MesVencto = Convert.ToString(DateTime.Now.Month.ToString());
            ConverterMes(painel_Meta);
            cmbMes.Text = painel_Meta.MesVencto;
            cmbSituacao.SelectedIndex = 5;
            cmbTipoDesp.SelectedIndex = -1;
            txtConsumoMeta.Text = "R$ 0,00";
            txtMeta.Text = "R$ 0,00";
            txtSaldoMeta.Text = "R$ 0,00";
            txtSaldoMeta.ForeColor = Color.Black;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregaDadosPainel();

        }

        private void btnPesquisaCat_Click(object sender, EventArgs e)
        {
            PesquisaCategoria();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparFiltros();
        }

        private void GerarExcel()
        {
            Excel.Application app = new Excel.Application();
            Excel._Workbook worBook = app.Workbooks.Add(1);
            Excel.Worksheet worksheet = null;
            object misValue = System.Reflection.Missing.Value;
            //worksheet = worBook.Sheets["Plan1"];
            worksheet = worBook.ActiveSheet;
            worksheet.Name = "Lista Meta";

            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = "Painel Meta";
            saveFileDialog.DefaultExt = ".xlsx";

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

                        //for (int i = 0; i < dataGrid.Rows.Count; i++)
                        //{
                        //    for (int j = 0; j < dataGrid.Columns.Count; j++)
                        //    {
                        //        worksheet.Cells[i + 2, j + 1] = dataGrid.Rows[i].Cells[j].Value?.ToString();
                        //    }
                        //}
                        for (int i = 0; i < dataGrid.Rows.Count; i++)
                        {

                            for (int j = 0; j < dataGrid.Columns.Count; j++)
                            {

                                if (j == 2 || j == 3 || j == 4)
                                {
                                    double valor = Convert.ToDouble(dataGrid.Rows[i].Cells[j].Value?.ToString());
                                    worksheet.Cells[i + 2, j + 1].NumberFormat = "#.###0,00";
                                    worksheet.Cells[i + 2, j + 1] = valor;
                                }
                                else
                                {
                                    worksheet.Cells[i + 2, j + 1] = dataGrid.Rows[i].Cells[j].Value?.ToString();
                                }

                                worksheet.get_Range("A:K").EntireColumn.AutoFit();
                            }
                            if (dataGrid.Rows.Count == (i + 1))
                            {
                                string totais = "Totais";
                                worksheet.Cells[i + 3, 2] = totais;
                                worksheet.Rows[(i + 3)].Font.Bold = true;

                                worksheet.Cells[i + 3, 2 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 3] = totalContas;

                                worksheet.Cells[i + 3, 3 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 4] = valorMeta;

                                worksheet.Cells[i + 3, 4 + 1].NumberFormat = "#.###0,00";
                                worksheet.Cells[i + 3, 5] = saldoMeta;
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            GerarExcel();
        }

        private void btnCategoria_Click(object sender, EventArgs e)
        {
            FrmSelecionarCategoria selecionarCategoria = new FrmSelecionarCategoria(AcaoNaTela.Consultar, conexao);
            selecionarCategoria.Show();
            CarregaDadosPainel();
        }

        private void btnLancDesp_Click(object sender, EventArgs e)
        {
            frmPainelLancamentoDespesa selecionarPainelLacamentoDespesa = new frmPainelLancamentoDespesa(conexao);
            selecionarPainelLacamentoDespesa.ShowDialog();
            selecionarPainelLacamentoDespesa.Dispose();
            CarregaDadosPainel();
        }

        private void cmbSituacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregaDadosPainel();

        }

        private void btnResumo_Click(object sender, EventArgs e)
        {
            frmConsultaValoresTipoDesp selecionarConsultaValoresTipoDesp = new frmConsultaValoresTipoDesp(conexao);
            selecionarConsultaValoresTipoDesp.ShowDialog();
            selecionarConsultaValoresTipoDesp.Dispose();
        }
    }
}

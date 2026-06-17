using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmSelecionarLancamentoInvestimento : Form
    {
        public int codigo = 0;
        public LancamentoInvestimento lancamentoInvestimentoSelecionado { get; set; }

        private ConexaoDados conexao;

        public frmSelecionarLancamentoInvestimento(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void CarregaDataGrid(LancamentoInvestimento_C lancamentoInvestimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = lancamentoInvestimento_C;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdLancInv", "InvDesc", "CodPrdInv", "PrdDesc", "CodTipo", "TipDesc", "TipCat", "CodCrt", "CrtDesc", "CodObjInv", "ObjDesc", "IdDesp", "InvData", "InvVenc", "InvRend", "InvIdx", "InvTax", "InvRsc", "InvVlrIni", "InvVlrLiq", "InvRendLiqAtu",  "InvVlrAtu","InvRendBruAtu", "InvDtRendAtu", "InvDtRes", "GerarDespesa", "InvRecor", "InvQtdRec", "InvNumRec", "InvSeqRec", "SeqIdInv", "InvMoeda", "Moeda", "CodUserLanc", "UserLanc", "DataLanc", "CodUserAlt", "UserAlt", "DataAlt", "AporteTotal", "CodDesp", "DescDesp", "CodComp", "DescComp", "CodTipoPagto", "DescTipoPagto" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Cod. Prod.", "Produto Investimento", "Cod. Tipo", "Tipo Inv.", "Cat. Inv", "Cod.Crt", "Corretora", "Cod. Obj. Inv", "Objetivo", "Id. Desp", "Data Inv.", "Vencimento", "% Rend.", "Indexador", "Taxas", "Risco", "Valor Ini.",  "Valor Liq.", "Rend. Liquído", "Valor Bru.", "Rend. Bruto", "Dt. Atualização", "Dt. Resgate", "Gerar Despesa", "Recorrente",  "Qtde. Recor.", "Num. Recor.", "Seq. Recor.", "Seq. Inv", "Cod. Moeda", "Moeda", "Cod. User Lanc.", "User. Lanc.", "Dt. Lanc.", "Cod. User Alt.", "User. Alt.", "Dt. Alt.", "AporteTotal", "Cod.Desp.", "Despesa", "Cod.Comp.", "Comprador", "Cod. Pagto", "Forma Pagto" });
            dataGrid.Columns["IdLancInv"].DisplayIndex = 0;
            dataGrid.Columns["IdLancInv"].HeaderText = "Código";
            dataGrid.Columns["InvData"].DisplayIndex = 1;
            dataGrid.Columns["InvData"].HeaderText = "Data Inv.";
            dataGrid.Columns["InvDesc"].DisplayIndex = 2;
            dataGrid.Columns["InvDesc"].HeaderText = "Descrição Inv.";
            dataGrid.Columns["ObjDesc"].DisplayIndex = 3;
            dataGrid.Columns["ObjDesc"].HeaderText = "Objetivo Inv.";
            dataGrid.Columns["InvRend"].DisplayIndex = 4;
            dataGrid.Columns["InvRend"].HeaderText = "% Rend.";
            dataGrid.Columns["InvIdx"].DisplayIndex = 5;
            dataGrid.Columns["InvIdx"].HeaderText = "Indexador";
            dataGrid.Columns["InvVenc"].DisplayIndex = 6;
            dataGrid.Columns["InvVenc"].HeaderText = "Vencimento";
            dataGrid.Columns["Moeda"].DisplayIndex = 7;
            dataGrid.Columns["Moeda"].HeaderText = "Moeda";
            dataGrid.Columns["AporteTotal"].DisplayIndex = 8;
            dataGrid.Columns["AporteTotal"].HeaderText = "Valor Ini. C/ Aporte";
            dataGrid.Columns["InvVlrAtu"].DisplayIndex = 9;
            dataGrid.Columns["InvVlrAtu"].HeaderText = "Valor Bruto";
            dataGrid.Columns["InvVlrLiq"].DisplayIndex = 10;
            dataGrid.Columns["InvVlrLiq"].HeaderText = "Valor Liquído";
            dataGrid.Columns["InvRendBruAtu"].DisplayIndex = 11;
            dataGrid.Columns["InvRendBruAtu"].HeaderText = "Rend. Bruto";
            dataGrid.Columns["InvRendLiqAtu"].DisplayIndex = 12;
            dataGrid.Columns["InvRendLiqAtu"].HeaderText = "Rend. Liquído";
            dataGrid.Columns["InvDtRendAtu"].DisplayIndex = 13;
            dataGrid.Columns["InvDtRendAtu"].HeaderText = "Dt. Atualização";
            dataGrid.Columns["IdDesp"].DisplayIndex = 14;
            dataGrid.Columns["IdDesp"].HeaderText = "ID. Despesa";
            dataGrid.Columns["GerarDespesa"].DisplayIndex = 15;
            dataGrid.Columns["GerarDespesa"].HeaderText = "Gerar Despesa";
            dataGrid.Columns["InvDtRes"].DisplayIndex = 16;
            dataGrid.Columns["InvDtRes"].HeaderText = "Resgate";

            /*
            dataGrid.Columns["IdLancInv"].DisplayIndex = 16;
            dataGrid.Columns["IdLancInv"].HeaderText = "Recorrente";
            dataGrid.Columns["InvData"].DisplayIndex = 17;
            dataGrid.Columns["InvData"].HeaderText = "Qtde. Recor.";
            dataGrid.Columns["InvDesc"].DisplayIndex = 18;
            dataGrid.Columns["InvDesc"].HeaderText = "Num. Recor.";
            dataGrid.Columns["ObjDesc"].DisplayIndex = 19;
            dataGrid.Columns["ObjDesc"].HeaderText = "Seq. Recor.";
            dataGrid.Columns["InvRend"].DisplayIndex = 20;
            dataGrid.Columns["InvRend"].HeaderText = "Seq. Inv";
            dataGrid.Columns["InvIdx"].DisplayIndex = 21;
            dataGrid.Columns["InvIdx"].HeaderText = "Cod. Moeda";
            dataGrid.Columns["InvVlrAtu"].DisplayIndex = 22;
            dataGrid.Columns["InvVlrAtu"].HeaderText = "Dt. Lanc.";
            dataGrid.Columns["InvVenc"].DisplayIndex = 23;
            dataGrid.Columns["InvVenc"].HeaderText = "Cod. User Lanc.";
            dataGrid.Columns["Moeda"].DisplayIndex = 24;
            dataGrid.Columns["Moeda"].HeaderText = "User. Lanc.";
            dataGrid.Columns["InvVlrAtu"].DisplayIndex = 25;
            dataGrid.Columns["InvVlrAtu"].HeaderText = "Dt. Alt.";
            dataGrid.Columns["AporteTotal"].DisplayIndex = 26;
            dataGrid.Columns["AporteTotal"].HeaderText = "Cod. User Alt.";
            dataGrid.Columns["InvVlrIni"].DisplayIndex = 27;
            dataGrid.Columns["InvVlrIni"].HeaderText = "User. Alt.";
            dataGrid.Columns["InvVlrIni"].DisplayIndex = 28;
            dataGrid.Columns["InvVlrIni"].HeaderText = "Gerar Despesa";
            */
            this.dataGrid.Columns[18].DefaultCellStyle.Format = "N2";
            this.dataGrid.Columns[19].DefaultCellStyle.Format = "N2";
            this.dataGrid.Columns[20].DefaultCellStyle.Format = "N2";
            this.dataGrid.Columns[41].DefaultCellStyle.Format = "N2";
            this.dataGrid.Columns[52].DefaultCellStyle.Format = "N2";                                              /*10*/                                       /*20*/                                          /*30*/
            formataGridView.DefinirLarguraColunas(new List<int>() { 60, 180, 110, 180, 100, 170, 150, 90, 110, 130, 160, 130, 100, 100, 95, 90, 90, 90, 97, 105, 115, 120, 130, 100, 140, 90, 120, 120, 110, 90, 140, 70, 90, 160, 120, 160, 160, 100, 120, 160,120, 100, 140, 120, 140, 120, 140 });
        }

        private void CarregaDados(int ativo)
        {
            var lancamentoInvestimento_N = new LancamentoInvestimento_N(conexao);
            var lancamentoInvestimento_C = new LancamentoInvestimento_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                lancamentoInvestimento_C = lancamentoInvestimento_N.CarregaDados(codigoDigitado, descricaoNull, ativo, 0);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);
                lancamentoInvestimento_C = lancamentoInvestimento_N.CarregaDados(codigoNull, novoTexto, ativo, 0);
            }
            CarregaDataGrid(lancamentoInvestimento_C);
            txtPesquisar.Focus();
        }

        private void Status()
        {
            int listarAtivos;
            if (chkListarTodos.Checked == false)
                listarAtivos = 0;
            else
                listarAtivos = 1;
            CarregaDados(listarAtivos);
        }

        private void Novo()
        {
            frmLancamentoInvestimento lancamentoInvestimento = new frmLancamentoInvestimento(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = lancamentoInvestimento.ShowDialog();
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
            LancamentoInvestimento lancamentoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoInvestimento);
            frmLancamentoInvestimento lancamentoInvestimentoAlterar = new frmLancamentoInvestimento(AcaoNaTela.Alterar, lancamentoInvestimentoSelecionado, conexao);
            DialogResult dialogResult = lancamentoInvestimentoAlterar.ShowDialog();
            //if (dialogResult == DialogResult.Yes)
            //{
               // txtPesquisar.Text = lancamentoInvestimentoSelecionado.IdLancInv.ToString();
                Status();
            //}
        }

        private void Excluir()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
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
            LancamentoInvestimento lancamentoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoInvestimento);

            cx.Conectar();
            cx.IniciarTransacao();
            LancamentoInvestimento_N lancamentoInvestimento_N = new LancamentoInvestimento_N(cx);
          
            try
            {

                lancamentoInvestimento_N.ExcluirTodosAporte(lancamentoInvestimentoSelecionado.IdLancInv);
                lancamentoInvestimento_N.ExcluirTodosMovto(lancamentoInvestimentoSelecionado.IdLancInv, 1);
                lancamentoInvestimento_N.Excluir(lancamentoInvestimentoSelecionado.IdLancInv);

                //try
                //{

                //}
                //catch (Exception ex)
                //{
                //    MFMessageBox.Show("Não foi possível Excluir Aporte Investimento. Detalhes: " + lancamentoInvestimentoSelecionado.IdLancInv + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    cx.CancelarTransacao();
                //    cx.Desconectar();
                //    return;
                //}

                //try
                //{

                //}
                //catch (Exception ex)
                //{
                //    MFMessageBox.Show("Não foi possível Excluir Movimento Investimento. Detalhes: " + lancamentoInvestimentoSelecionado.IdLancInv + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    cx.CancelarTransacao();
                //    cx.Desconectar();
                //    return;
                //}

                //try
                //{

                //    MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //}
                //catch (Exception ex)
                //{

                //}
                cx.TerminarTransacao();
                cx.Desconectar();
                txtPesquisar.Clear();
                Status();
            }
            catch (Exception ex)
            {
                MFMessageBox.Show("Não foi possível Excluir o Lançamento Investimento. Detalhes: " + lancamentoInvestimentoSelecionado.IdLancInv + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cx.CancelarTransacao();
                cx.Desconectar();
                return;
            }

            
        }

        private void Consultar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            LancamentoInvestimento lancamentoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoInvestimento);
            frmLancamentoInvestimento tipoInvestimentoConsultar = new frmLancamentoInvestimento(AcaoNaTela.Consultar, lancamentoInvestimentoSelecionado, conexao);
            tipoInvestimentoConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            lancamentoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoInvestimento);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void GerarExcel()
        {
            Excel.Application app = new Excel.Application();
            Excel._Workbook worBook = app.Workbooks.Add(1);
            Excel.Worksheet worksheet = null;
            object misValue = System.Reflection.Missing.Value;
            //worksheet = worBook.Sheets["Plan1"];
            worksheet = worBook.ActiveSheet;
            worksheet.Name = "Lista Investimentos";

            var saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = "Investimentos";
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
                                /*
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
                                */
                                worksheet.Cells[i + 2, j + 1] = dataGrid.Rows[i].Cells[j].Value?.ToString();

                                worksheet.get_Range("A:K").EntireColumn.AutoFit();
                            }
                            /*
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
                            */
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


        private void chkListarTodos_CheckedChanged(object sender, EventArgs e)
        {
            Status();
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

        private void btnReplicar_Click(object sender, EventArgs e)
        {

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmSelecionarLancamentoInvestimento_Load(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarLancamentoInvestimento_KeyDown(object sender, KeyEventArgs e)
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

        private void btnExcel_Click(object sender, EventArgs e)
        {
            GerarExcel();
        }
    }
}

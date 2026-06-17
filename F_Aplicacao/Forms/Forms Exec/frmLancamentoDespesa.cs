using System;
using System.Drawing;
using System.Windows.Forms;
using C_Objeto_Transferencia;
using C_Negocios;
using C_Modelo;
using C_Acesso_a_Dados;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmLancamentoDespesa : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
#pragma warning disable CS0649 // Campo "frmLancamentoDespesa.valParRecor" nunca é atribuído e sempre terá seu valor padrão null
        string valParRecor;
#pragma warning restore CS0649 // Campo "frmLancamentoDespesa.valParRecor" nunca é atribuído e sempre terá seu valor padrão null
#pragma warning disable CS0169 // O campo "frmLancamentoDespesa.dataVencParRecor" nunca é usado
        DateTime dataVencParRecor;
#pragma warning restore CS0169 // O campo "frmLancamentoDespesa.dataVencParRecor" nunca é usado
        private ConexaoDados conexao;

        public frmLancamentoDespesa(AcaoNaTela acaoNaTela, LancamentoDespesa lancamentoDespesa, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            txtDataPagto.MaxLength = 10;
            txtDescricao.MaxLength = 50;
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Lancamento Despesa";
                ActiveControl = txtData;
                cmbPagamento.SelectedIndex = 0;
                cmbTipoData.SelectedIndex = 0;
                cmbTipoRecor.SelectedIndex = 0;
                cmbRecorrencia.SelectedIndex = 0;
                if (cmbPagamento.SelectedIndex == 0)
                {
                    txtCodPagto1.Text = (1).ToString();
                    txtPagto1.Text = "Pendente";
                }
                lblAnoRecor.Visible = false;
                txtAnoRecor.Visible = false;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Lancamento Despesa";
                CarregarTela(lancamentoDespesa);
                cmbRecorrencia.Enabled = false;
                cmbTipoData.Enabled = false;
                cmbTipoRecor.Enabled = false;
                pnlParcela.Visible = false;
                Iniciar();
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Excluir)
            {
                this.Text = "Excluir Lancamento Despesa";
                ParametrosExcluirConsultar(lancamentoDespesa);
                pnlParcela.Visible = false;
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Lancamento Despesa";
                ParametrosExcluirConsultar(lancamentoDespesa);
                pnlParcela.Visible = false;
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Null)
            {
                this.Text = "Lancamento Despesa";
                pnlParcela.Visible = false;
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Replicar)
            {
                this.Text = "Replicar Lancamento Despesa";
                CarregarTela(lancamentoDespesa);
                ActiveControl = txtData;
                cmbPagamento.SelectedIndex = 0;
                cmbTipoData.SelectedIndex = 0;
                cmbTipoRecor.SelectedIndex = 0;
                cmbRecorrencia.SelectedIndex = 0;
                if (cmbPagamento.SelectedIndex == 0)
                {
                    txtCodPagto1.Text = (1).ToString();
                    txtPagto1.Text = "Pendente";
                }
            }
        }

        private void Iniciar()
        {
            txtDataPagto.MaxLength = 10;
            txtDescricao.MaxLength = 50;
        }

        private void ParametrosExcluirConsultar(LancamentoDespesa lancamentoDespesa)
        {
            CarregarTela(lancamentoDespesa);
            txtCodigo.ReadOnly = true;
            txtCodDesp.ReadOnly = true;
            txtCodComp.ReadOnly = true;
            txtDescricao.ReadOnly = true;
            txtValor.ReadOnly = true;
            txtDesconto.ReadOnly = true;
            txtJuros.ReadOnly = true;
            txtValorPago.ReadOnly = true;
            txtValPagto1.ReadOnly = true;
            txtValPagto2.ReadOnly = true;
            txtValPagto3.ReadOnly = true;
            txtCodPagto1.ReadOnly = true;
            txtCodPagto2.ReadOnly = true;
            txtCodPagto3.ReadOnly = true;
            txtDataPagto.ReadOnly = true;
            txtData.Enabled = false;
            txtVenc.Enabled = false;
            txtDescricao.TabStop = false;
            btnPesquisaDesp.Enabled = false;
            btnPesquisaComp.Enabled = false;
            btnPesquisaDesp.Enabled = false;
            btnPesquisaPagto1.Enabled = false;
            btnPesquisaPagto2.Enabled = false;
            btnPesquisaPagto2.Enabled = false;
            btnAddDesp1.Enabled = false;
            btnAddDesp2.Enabled = false;
            btnDelDesp1.Enabled = false;
            btnDelDesp2.Enabled = false;
            btnDelDesp3.Enabled = false;
            cmbRecorrencia.Enabled = false;
            cmbPagamento.Enabled = false;
            cmbTipoData.Enabled = false;
            cmbTipoRecor.Enabled = false;
            txtCodigo.BackColor = Color.White;
            txtCodDesp.BackColor = Color.White;
            txtCodComp.BackColor = Color.White;
            txtDescricao.BackColor = Color.White;
            txtValor.BackColor = Color.White;
            txtDesconto.BackColor = Color.White;
            txtJuros.BackColor = Color.White;
            txtValPagto1.BackColor = Color.White;
            txtValPagto2.BackColor = Color.White;
            txtValPagto3.BackColor = Color.White;
            txtCodPagto1.BackColor = Color.White;
            txtCodPagto2.BackColor = Color.White;
            txtCodPagto3.BackColor = Color.White;
            txtDataPagto.BackColor = Color.White;
            txtCodigo.BackColor = Color.White;
            if (acaoNaTelaSelecionada == AcaoNaTela.Consultar)
            {
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                lancamentoDespesa.contador = Convert.ToInt32(new LancamentoDespesa_N(conexao).ContRecor(lancamentoDespesa.SeqLancPagto));
                lancamentoDespesa.ContadorNaoPaga = Convert.ToInt32(new PagamentoDespesa_N(conexao).ContRecorNaoPaga(lancamentoDespesa.SeqLancPagto));
                txtContador.Text = lancamentoDespesa.contador.ToString();
                if (cmbRecorrencia.SelectedIndex == 1)
                {
                    btnGravar.Visible = false;
                    btnExcluir.Visible = true;
                    btnExcluirTodos.Visible = true;
                    btnExcluirTodos.Text = "Excluir todas as " + lancamentoDespesa.contador + " Recorrências";
                    btnExcluirNaoPagas.Visible = true;
                    btnExcluirNaoPagas.Text = "Excluir as " + lancamentoDespesa.ContadorNaoPaga + " Recorrências não pagas";
                    btnExcluir.Focus();
                }

                //else if (cmbTipoData.SelectedIndex == 1)
                //{
                //    btnGravar.Visible = false;
                //    btnExcluir.Visible = true;
                //    btnExcluirTodos.Visible = true;
                //    btnExcluirTodos.Text = "Excluir todas as " + lancamentoDespesa.contador + " Parcelas";
                //    btnExcluir.Focus();
                //}
                else if (cmbRecorrencia.SelectedIndex == 0)
                {
                    btnGravar.Visible = false;
                    btnExcluir.Visible = true;
                    btnExcluir.Focus();
                }
            }

        }

        private void CarregarTela(LancamentoDespesa lancamentoDespesa)
        {
            string valorDespConvertido = lancamentoDespesa.ValDesp.ToString("N2");
            string valorDescDespConvertido = lancamentoDespesa.ValDesc.ToString("N2");
            string valorJurosConvertido = lancamentoDespesa.ValJuros.ToString("N2");
            string valorTotalConvertido = lancamentoDespesa.ValTotal.ToString("N2");
            string valorPagto1Convertido = lancamentoDespesa.ValPagto1.ToString("N2");
            string valorPagto2Convertido = lancamentoDespesa.ValPagto2.ToString("N2");
            string valorPagto3Convertido = lancamentoDespesa.ValPagto3.ToString("N2");
            if (acaoNaTelaSelecionada != AcaoNaTela.Replicar)
            {
                txtCodigo.Text = lancamentoDespesa.IdDesp.ToString();
                txtIdPagto.Text = lancamentoDespesa.IdPagto.ToString();
                txtData.Text = lancamentoDespesa.DataDesp.ToString();
                cmbPagamento.Text = lancamentoDespesa.PagRel;
                txtValorPago.Text = valorTotalConvertido;
                cmbRecorrencia.Text = lancamentoDespesa.PagRecor;
                lblSeqRecor.Text = lancamentoDespesa.SeqRecor.ToString();
                lblNumRecor.Text = lancamentoDespesa.NumRecor.ToString();
                if (lancamentoDespesa.CodPagto1 > 0)
                {
                    lblCodPagto1.Visible = true;
                    txtCodPagto1.Visible = true;
                    lblFormaPagto1.Visible = true;
                    txtPagto1.Visible = true;
                    btnPesquisaPagto1.Visible = true;
                    txtSifrao1.Visible = true;
                    txtValPagto1.Visible = true;
                    btnAddDesp1.Visible = true;
                    btnDelDesp1.Visible = true;
                    txtCodPagto1.Text = lancamentoDespesa.CodPagto1.ToString();
                    txtPagto1.Text = lancamentoDespesa.NomPagto1;
                    txtValPagto1.Text = valorPagto1Convertido;
                }
                else
                {
                    lblCodPagto1.Visible = false;
                    txtCodPagto1.Visible = false;
                    lblFormaPagto1.Visible = false;
                    txtPagto1.Visible = false;
                    btnPesquisaPagto1.Visible = false;
                    txtSifrao1.Visible = false;
                    txtValPagto1.Visible = false;
                    btnAddDesp1.Visible = false;
                    btnDelDesp1.Visible = false;
                    txtCodPagto1.Text = null;
                    txtPagto1.Text = null;
                    txtValPagto1.Text = "0,00";
                }
                if (lancamentoDespesa.CodPagto2 > 0)
                {
                    lblCodPagto2.Visible = true;
                    txtCodPagto2.Visible = true;
                    lblFormaPagto2.Visible = true;
                    txtPagto2.Visible = true;
                    btnPesquisaPagto2.Visible = true;
                    txtSifrao2.Visible = true;
                    txtValPagto2.Visible = true;
                    btnAddDesp2.Visible = true;
                    btnDelDesp2.Visible = true;
                    txtCodPagto2.Text = lancamentoDespesa.CodPagto2.ToString();
                    txtPagto2.Text = lancamentoDespesa.NomPagto2;
                    txtValPagto2.Text = valorPagto2Convertido;
                }
                else
                {
                    lblCodPagto2.Visible = false;
                    txtCodPagto2.Visible = false;
                    lblFormaPagto2.Visible = false;
                    txtPagto2.Visible = false;
                    btnPesquisaPagto2.Visible = false;
                    txtSifrao2.Visible = false;
                    txtValPagto2.Visible = false;
                    btnAddDesp2.Visible = false;
                    btnDelDesp2.Visible = false;
                    txtCodPagto2.Text = null;
                    txtPagto2.Text = null;
                    txtValPagto2.Text = "0,00";
                }

                if (lancamentoDespesa.CodPagto3 > 0)
                {
                    lblCodPagto3.Visible = true;
                    txtCodPagto3.Visible = true;
                    lblFormaPagto3.Visible = true;
                    txtPagto3.Visible = true;
                    btnPesquisaPagto3.Visible = true;
                    txtSifrao3.Visible = true;
                    txtValPagto3.Visible = true;
                    btnDelDesp3.Visible = true;
                    txtCodPagto3.Text = lancamentoDespesa.CodPagto3.ToString();
                    txtPagto3.Text = lancamentoDespesa.NomPagto3;
                    txtValPagto3.Text = valorPagto3Convertido;
                }
                else
                {
                    lblCodPagto3.Visible = false;
                    txtCodPagto3.Visible = false;
                    lblFormaPagto3.Visible = false;
                    txtPagto3.Visible = false;
                    btnPesquisaPagto3.Visible = false;
                    txtSifrao3.Visible = false;
                    txtValPagto3.Visible = false;
                    btnDelDesp3.Visible = false;
                    txtCodPagto3.Text = null;
                    txtPagto3.Text = null;
                    txtValPagto3.Text = "0,00";
                }
                if (lancamentoDespesa.CodPagto1 > 0 || lancamentoDespesa.CodPagto2 > 0 || lancamentoDespesa.CodPagto3 > 0)
                {
                    lblSomaPagto.Visible = true;
                    txtSomaPagto.Visible = true;
                    txtSifraoSomaPagto.Visible = true;
                    CalculoSomaPagto();
                }
                else
                {
                    lblSomaPagto.Visible = false;
                    txtSomaPagto.Visible = false;
                    txtSifraoSomaPagto.Visible = false;
                }
                txtSeqLancPagto.Text = lancamentoDespesa.SeqLancPagto.ToString();
                txtVenc.Text = lancamentoDespesa.DataVenc.ToString();
                txtDataPagto.Text = lancamentoDespesa.DataPagto.Value.ToShortDateString();
                txtuserlanc.Text = lancamentoDespesa.CodUserLanc.ToString();
                txtdatalanc.Text = lancamentoDespesa.DataLanc.ToString();
                txtuseralt.Text = lancamentoDespesa.CodUserAlt.ToString();
                txtdataalt.Text = lancamentoDespesa.DataAlt.ToString();
            }
            else
            {
                txtData.Text = DateTime.Now.ToShortDateString();
            }
            txtCodDesp.Text = lancamentoDespesa.CodDesp.ToString();
            txtDespesa.Text = lancamentoDespesa.DescDesp;
            txtCodCat.Text = lancamentoDespesa.CodCat.ToString();
            txtCatDesp.Text = lancamentoDespesa.CatDesp.ToString();
            txtDescricao.Text = lancamentoDespesa.DetDesp;
            txtCodComp.Text = lancamentoDespesa.CodComp.ToString();
            txtComprador.Text = lancamentoDespesa.NomComp;
            //txtValor.Text = lancamentoDespesa.ValDesp.ToString();
            txtValor.Text = valorDespConvertido;
            txtDesconto.Text = valorDescDespConvertido;
            txtJuros.Text = valorJurosConvertido;
            //cmbTipoData.Text = lancamentoDespesa.PagParc;

        }

        private int SequenceIdLanc(LancamentoDespesa lancamentoDespesa)
        {
            return lancamentoDespesa.SeqIdDesp = new LancamentoDespesa_N(conexao).NewID();
        }

        private int SequenceIdPagto(LancamentoDespesa lancamentoDespesa)
        {
            return lancamentoDespesa.SeqIdPagto = new PagamentoDespesa_N(conexao).SequenceIdPgto();
        }

        //private int SequenceParc(LancamentoDespesa lancamentoDespesa)
        //{
        //    if (cmbTipoData.SelectedIndex == 1)
        //    {
        //        return lancamentoDespesa.SeqParc = new PagamentoDespesa_N(conexao).SequenceParc();
        //    }
        //    else
        //    {
        //        return lancamentoDespesa.SeqParc = 0;
        //    }
        //}

        private int SequenceRecor(LancamentoDespesa lancamentoDespesa)
        {

            if (cmbRecorrencia.SelectedIndex == 1)
            {
                return lancamentoDespesa.SeqRecor = new LancamentoDespesa_N(conexao).SequenceRecor();
            }
            else
            {
                return lancamentoDespesa.SeqRecor = 0;
            }
        }


        private int SequenceLancPagto(LancamentoDespesa lancamentoDespesa)
        {
            return lancamentoDespesa.SeqLancPagto = new LancamentoDespesa_N(conexao).SequenceLancPagto();
        }

        private void InsertUpdatePagto(LancamentoDespesa lancamentoDespesa)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir || acaoNaTelaSelecionada == AcaoNaTela.Replicar)
            {
                SequenceIdPagto(lancamentoDespesa);
                lancamentoDespesa.IdPagto = lancamentoDespesa.SeqIdPagto;
            }

            if ((int.Parse(txtQtdeRecor.Text) == 0))
            {
                lancamentoDespesa.DataVenc = Convert.ToDateTime(txtVenc.Text);
                lancamentoDespesa.PagParc = cmbTipoData.Text;
                lancamentoDespesa.ValDesp = Convert.ToDouble(txtValor.Text);
            }
            lancamentoDespesa.PagRel = cmbPagamento.Text;
            lancamentoDespesa.ValDesc = Convert.ToDouble(txtDesconto.Text);
            lancamentoDespesa.ValJuros = Convert.ToDouble(txtJuros.Text);

            if (cmbPagamento.SelectedIndex == 0)
            {
                txtCodPagto1.Text = (1).ToString();
                lancamentoDespesa.CodPagto1 = Convert.ToInt32(txtCodPagto1.Text);
            }
            else
            {
                lancamentoDespesa.CodPagto1 = Convert.ToInt32(txtCodPagto1.Text);
            }
            if (txtCodPagto1.Text == "")
            {
                txtCodPagto1.Text = (0).ToString();
            }
            else
            {
                lancamentoDespesa.CodPagto1 = Convert.ToInt32(txtCodPagto1.Text);
            }
            if (txtCodPagto2.Text == "")
            {
                txtCodPagto2.Text = (0).ToString();
            }
            else
            {
                lancamentoDespesa.CodPagto2 = Convert.ToInt32(txtCodPagto2.Text);
            }
            if (txtCodPagto3.Text == "")
            {
                txtCodPagto3.Text = (0).ToString();
            }
            else
            {
                lancamentoDespesa.CodPagto3 = Convert.ToInt32(txtCodPagto3.Text);
            }
            if (txtDataPagto.Text == "")
            {
                txtDataPagto.Text = null;
            }
            else
            {
                lancamentoDespesa.DataPagto = (Convert.ToDateTime(txtDataPagto.Text));
            }
            //if (lancamentoDespesa.PagRel == "Não")
            //{
            //    lancamentoDespesa.ValTotal = Convert.ToDouble(txtValorPago.Text = "0,00");
            //}
            //else
            //{
            lancamentoDespesa.ValTotal = Convert.ToDouble(txtValorPago.Text);
            //}

            if (txtValPagto1.Text == "")
            {
                txtValPagto1.Text = "0,00";
            }
            else
            {
                //if (lancamentoDespesa.PagParc == "Sim")
                //{
                //    lancamentoDespesa.ValPagto1
                //}
                lancamentoDespesa.ValPagto1 = Convert.ToDouble(txtValPagto1.Text);
            }

            if (txtValPagto2.Text == "")
            {
                txtValPagto2.Text = "0,00";
            }
            else
            {
                lancamentoDespesa.ValPagto2 = Convert.ToDouble(txtValPagto2.Text);
            }

            if (txtValPagto3.Text == "")
            {
                txtValPagto3.Text = "0,00";
            }
            else
            {
                lancamentoDespesa.ValPagto3 = Convert.ToDouble(txtValPagto3.Text);
            }
        }

        private void InserirAlterarDesp(LancamentoDespesa lancamentoDespesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            var lancamentoDespesa_N = new LancamentoDespesa_N(cx);
            var pagamentoDepesa_N = new PagamentoDespesa_N(cx);
            cx.Conectar();
            cx.IniciarTransacao();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                SequenceLancPagto(lancamentoDespesa);
                if ((int.Parse(txtQtdeRecor.Text) == 0))
                {
                    try
                    {
                        SequenceIdLanc(lancamentoDespesa);
                        lancamentoDespesa.IdDesp = lancamentoDespesa.SeqIdDesp;
                        lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                        lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                        lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                        lancamentoDespesa.DetDesp = txtDescricao.Text;
                        lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                        lancamentoDespesa.PagRecor = cmbRecorrencia.Text;
                        lancamentoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                        lancamentoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                        lancamentoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                        lancamentoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                        lancamentoDespesa_N.Inserir(lancamentoDespesa);

                        InsertUpdatePagto(lancamentoDespesa);
                        lancamentoDespesa.IdPagto = lancamentoDespesa.SeqIdPagto;
                        lancamentoDespesa.IdDespPagto = lancamentoDespesa.SeqIdDesp;
                        int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                        if (validaMetaCat > 0)
                        {
                            lancamentoDespesa.IdMetaCat = validaMetaCat;
                        }

                        pagamentoDepesa_N.Inserir(lancamentoDespesa);
                        MFMessageBox.Show("Registro inserido com sucesso. " + lancamentoDespesa.SeqIdDesp, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cx.TerminarTransacao();
                        this.DialogResult = DialogResult.Yes;
                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível inserir o Lançamento da Despesa. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                        cx.CancelarTransacao();
                        cx.Desconectar();
                    }
                }

                else
                {
                    SequenceRecor(lancamentoDespesa);
                    //SequenceParc(lancamentoDespesa);

                    for (int i = 0; i < datagridRecorrencia.RowCount; i++)
                    {
                        SequenceIdLanc(lancamentoDespesa);
                        lancamentoDespesa.IdDesp = lancamentoDespesa.SeqIdDesp;
                        //lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                        lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                        lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                        lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                        lancamentoDespesa.ValDesp = Convert.ToDouble(datagridRecorrencia.Rows[i].Cells[4].Value);
                        lancamentoDespesa.DataVenc = Convert.ToDateTime(datagridRecorrencia.Rows[i].Cells[3].Value);
                        if (cmbTipoRecor.SelectedIndex == 0)
                        {
                            lancamentoDespesa.DataDesp = lancamentoDespesa.DataVenc;
                        }
                        else
                        {
                            lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                        }

                        lancamentoDespesa.PagRecor = cmbRecorrencia.Text;
                        lancamentoDespesa.PagParc = cmbTipoData.Text;
                        if (cmbRecorrencia.SelectedIndex == 0)
                        {
                            lancamentoDespesa.QtdRecor = 0;
                            lancamentoDespesa.NumRecor = 0;
                        }

                        else if (cmbRecorrencia.SelectedIndex == 1)
                        {
                            lancamentoDespesa.QtdRecor = Convert.ToInt32(txtQtdeRecor.Text);
                            lancamentoDespesa.AnoRecor = Convert.ToInt32(txtAnoRecor.Text);
                            lancamentoDespesa.NumRecor = Convert.ToInt32(datagridRecorrencia.Rows[i].Cells[1].Value);
                            if (txtInicioRecor.Text == (0).ToString())
                            {
                                if (txtAnoRecor.Text == (0).ToString())
                                {
                                    lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.QtdRecor;
                                }
                                else
                                {
                                    lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                                }
                            }

                            else
                            {
                                if (txtAnoRecor.Text == (0).ToString())
                                {
                                    lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + txtFimRecor.Text;
                                }
                                else
                                {
                                    lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                                }
                            }
                        }
                        #region gravar parcelado
                        //if (cmbTipoData.SelectedIndex == 0)
                        //{
                        //    lancamentoDespesa.SeqParc = 0;
                        //    lancamentoDespesa.QtdParc = 0;
                        //    lancamentoDespesa.NumParc = 0;
                        //}

                        //else if (cmbTipoData.SelectedIndex == 1)
                        //{
                        //    lancamentoDespesa.QtdParc = Convert.ToInt32(txtQtdeRecor.Text);
                        //    lancamentoDespesa.NumParc = Convert.ToInt32(datagridRecorrencia.Rows[i].Cells[2].Value);
                        //    lancamentoDespesa.AnoRecor = Convert.ToInt32(txtAnoRecor.Text);
                        //    if (txtInicioRecor.Text == (0).ToString())
                        //    {
                        //        if (txtAnoRecor.Text == (0).ToString())
                        //        {
                        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.QtdRecor;
                        //        }
                        //        else
                        //        {
                        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                        //        }
                        //    }

                        //    else
                        //    {
                        //        if (txtAnoRecor.Text == (0).ToString())
                        //        {
                        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + txtFimRecor.Text;
                        //        }
                        //        else
                        //        {
                        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                        //        }
                        //    }

                        //    lancamentoDespesa.DataPagto = lancamentoDespesa.DataVenc;
                        //    lancamentoDespesa.ValPagto1 = lancamentoDespesa.ValDesp.ToString();
                        //}
                        #endregion

                        lancamentoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                        lancamentoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                        lancamentoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                        lancamentoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                        lancamentoDespesa.IdDespPagto = lancamentoDespesa.SeqIdDesp;
                        try
                        {
                            lancamentoDespesa_N.Inserir(lancamentoDespesa);
                            InsertUpdatePagto(lancamentoDespesa);
                            pagamentoDepesa_N.Inserir(lancamentoDespesa);
                        }
                        catch (Exception ex)
                        {
                            MFMessageBox.Show("Não foi possível inserir o Lançamento da Despesa. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.DialogResult = DialogResult.No;
                            cx.CancelarTransacao();
                            cx.Desconectar();
                        }
                    }
                    this.DialogResult = DialogResult.Yes;
                    MFMessageBox.Show("Registros inseridos com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cx.TerminarTransacao();
                    cx.Desconectar();
                }
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                lancamentoDespesa.IdDesp = Convert.ToInt32(txtCodigo.Text);
                lancamentoDespesa.IdPagto = Convert.ToInt32(txtIdPagto.Text);
                lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                lancamentoDespesa.DetDesp = txtDescricao.Text;
                lancamentoDespesa.PagRecor = cmbRecorrencia.Text;
                lancamentoDespesa.DataVenc = Convert.ToDateTime(txtVenc.Text);
                lancamentoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                lancamentoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                lancamentoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                lancamentoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);

                DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        lancamentoDespesa_N.Alterar(lancamentoDespesa);
                        InsertUpdatePagto(lancamentoDespesa);
                        lancamentoDespesa.IdDespPagto = lancamentoDespesa.IdDesp;
                        int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                        if (validaMetaCat > 0)
                        {
                            lancamentoDespesa.IdMetaCat = validaMetaCat;
                        }
                        pagamentoDepesa_N.Alterar(lancamentoDespesa);
                        cx.TerminarTransacao();
                        MFMessageBox.Show("Registro alterado com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível alterar o Lançamento da Despesa: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                        cx.CancelarTransacao();
                    }

                    finally
                    {
                        cx.Desconectar();
                    }
                }

                #region Alteração multipla
                //if (lancamentoDespesa.SeqLancPagto > 0)
                //{
                //    DialogResult = MFMessageBox.Show("Deseja Alterar todos os registros futuros a partir do registro selecionado? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                //    if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                //    {
                //        int numRecorRestante = lancamentoDespesa.QtdRecor - lancamentoDespesa.NumRecor;
                //        for (int i = 0; i < numRecorRestante; i++)
                //        {
                //            SequenceIdLanc(lancamentoDespesa);
                //            lancamentoDespesa.IdDesp = lancamentoDespesa.SeqIdDesp;
                //            lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                //            lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                //            lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                //            lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                //            lancamentoDespesa.ValDesp = Convert.ToDouble(datagridRecorrencia.Rows[i].Cells[4].Value);
                //            lancamentoDespesa.DataVenc = Convert.ToDateTime(datagridRecorrencia.Rows[i].Cells[3].Value);
                //            lancamentoDespesa.PagRecor = cmbRecorrencia.Text;
                //            lancamentoDespesa.PagParc = cmbTipoData.Text;
                //            if (cmbRecorrencia.SelectedIndex == 0)
                //            {
                //                lancamentoDespesa.QtdRecor = 0;
                //                lancamentoDespesa.NumRecor = 0;
                //            }

                //            else if (cmbRecorrencia.SelectedIndex == 1)
                //            {
                //                lancamentoDespesa.QtdRecor = Convert.ToInt32(txtQtdeRecor.Text);
                //                lancamentoDespesa.AnoRecor = Convert.ToInt32(txtAnoRecor.Text);
                //                lancamentoDespesa.NumRecor = Convert.ToInt32(datagridRecorrencia.Rows[i].Cells[1].Value);
                //                if (txtInicioRecor.Text == (0).ToString())
                //                {
                //                    if (txtAnoRecor.Text == (0).ToString())
                //                    {
                //                        lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.QtdRecor;
                //                    }
                //                    else
                //                    {
                //                        lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                //                    }
                //                }

                //                else
                //                {
                //                    if (txtAnoRecor.Text == (0).ToString())
                //                    {
                //                        lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + txtFimRecor.Text;
                //                    }
                //                    else
                //                    {
                //                        lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                //                    }
                //                }
                //            }

                //            lancamentoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                //            lancamentoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                //            lancamentoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                //            lancamentoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                //            lancamentoDespesa.IdDespPagto = lancamentoDespesa.SeqIdDesp;
                //            try
                //            {
                //                lancamentoDespesa_N.Alterar(lancamentoDespesa);
                //                InsertUpdatePagto(lancamentoDespesa);
                //                lancamentoDespesa.IdDespPagto = lancamentoDespesa.IdDesp;
                //                int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                //                if (validaMetaCat > 0)
                //                {
                //                    lancamentoDespesa.IdMetaCat = validaMetaCat;
                //                }
                //                pagamentoDepesa_N.Alterar(lancamentoDespesa);
                //                cx.TerminarTransacao();
                //                MFMessageBox.Show("Registro inserido com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //            }
                //            catch (Exception ex)
                //            {
                //                MFMessageBox.Show("Não foi possível inserir o Lançamento da Despesa. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //                this.DialogResult = DialogResult.No;
                //                cx.CancelarTransacao();
                //                cx.Desconectar();
                //            }
                //        }
                //    }
                //    else
                //    {
                //        try
                //        {
                //            lancamentoDespesa_N.Alterar(lancamentoDespesa);
                //            InsertUpdatePagto(lancamentoDespesa);
                //            lancamentoDespesa.IdDespPagto = lancamentoDespesa.IdDesp;
                //            int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                //            if (validaMetaCat > 0)
                //            {
                //                lancamentoDespesa.IdMetaCat = validaMetaCat;
                //            }
                //            pagamentoDepesa_N.Alterar(lancamentoDespesa);
                //            cx.TerminarTransacao();
                //            MFMessageBox.Show("Registro inserido com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //        }
                //        catch (Exception ex)
                //        {
                //            MFMessageBox.Show("Não foi possível alterar o Lançamento da Despesa: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //            this.DialogResult = DialogResult.No;
                //            cx.CancelarTransacao();
                //        }

                //        finally
                //        {
                //            cx.Desconectar();
                //        }

                //    }
                //}
                //else
                //{
                //    DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                //    if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                //    {
                //        try
                //        {
                //            lancamentoDespesa_N.Alterar(lancamentoDespesa);
                //            InsertUpdatePagto(lancamentoDespesa);
                //            lancamentoDespesa.IdDespPagto = lancamentoDespesa.IdDesp;
                //            int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                //            if (validaMetaCat > 0)
                //            {
                //                lancamentoDespesa.IdMetaCat = validaMetaCat;
                //            }
                //            pagamentoDepesa_N.Alterar(lancamentoDespesa);
                //            cx.TerminarTransacao();
                //            MFMessageBox.Show("Registro inserido com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //        }
                //        catch (Exception ex)
                //        {
                //            MFMessageBox.Show("Não foi possível alterar o Lançamento da Despesa: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //            this.DialogResult = DialogResult.No;
                //            cx.CancelarTransacao();
                //        }

                //        finally
                //        {
                //            cx.Desconectar();
                //        }
                //    }
                //}
                #endregion
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Replicar)
            {
                SequenceLancPagto(lancamentoDespesa);
                if ((int.Parse(txtQtdeRecor.Text) == 0))
                {
                    try
                    {
                        SequenceIdLanc(lancamentoDespesa);
                        lancamentoDespesa.IdDesp = lancamentoDespesa.SeqIdDesp;
                        lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                        lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                        lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                        lancamentoDespesa.DetDesp = txtDescricao.Text;
                        lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                        lancamentoDespesa.PagRecor = cmbRecorrencia.Text;
                        lancamentoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                        lancamentoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                        lancamentoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                        lancamentoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                        lancamentoDespesa_N.Inserir(lancamentoDespesa);

                        InsertUpdatePagto(lancamentoDespesa);
                        lancamentoDespesa.IdPagto = lancamentoDespesa.SeqIdPagto;
                        lancamentoDespesa.IdDespPagto = lancamentoDespesa.SeqIdDesp;
                        int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                        if (validaMetaCat > 0)
                        {
                            lancamentoDespesa.IdMetaCat = validaMetaCat;
                        }

                        pagamentoDepesa_N.Inserir(lancamentoDespesa);
                        MFMessageBox.Show("Registro inserido com sucesso. Código: " + lancamentoDespesa.SeqIdDesp);
                        cx.TerminarTransacao();
                        this.DialogResult = DialogResult.Yes;
                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível inserir o Lançamento da Despesa. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                        cx.CancelarTransacao();
                        cx.Desconectar();
                    }
                }

                else
                {
                    SequenceRecor(lancamentoDespesa);
                    //SequenceParc(lancamentoDespesa);

                    for (int i = 0; i < datagridRecorrencia.RowCount; i++)
                    {
                        SequenceIdLanc(lancamentoDespesa);
                        lancamentoDespesa.IdDesp = lancamentoDespesa.SeqIdDesp;
                        //lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                        lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                        lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                        lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                        lancamentoDespesa.ValDesp = Convert.ToDouble(datagridRecorrencia.Rows[i].Cells[4].Value);
                        lancamentoDespesa.DataVenc = Convert.ToDateTime(datagridRecorrencia.Rows[i].Cells[3].Value);
                        if (cmbTipoRecor.SelectedIndex == 0)
                        {
                            lancamentoDespesa.DataDesp = lancamentoDespesa.DataVenc;
                        }
                        else
                        {
                            lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                        }
                        lancamentoDespesa.PagRecor = cmbRecorrencia.Text;
                        lancamentoDespesa.PagParc = cmbTipoData.Text;
                        if (cmbRecorrencia.SelectedIndex == 0)
                        {
                            lancamentoDespesa.QtdRecor = 0;
                            lancamentoDespesa.NumRecor = 0;
                        }

                        else if (cmbRecorrencia.SelectedIndex == 1)
                        {
                            lancamentoDespesa.QtdRecor = Convert.ToInt32(txtQtdeRecor.Text);
                            lancamentoDespesa.AnoRecor = Convert.ToInt32(txtAnoRecor.Text);
                            lancamentoDespesa.NumRecor = Convert.ToInt32(datagridRecorrencia.Rows[i].Cells[1].Value);
                            if (txtInicioRecor.Text == (0).ToString())
                            {
                                if (txtAnoRecor.Text == (0).ToString())
                                {
                                    lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.QtdRecor;
                                }
                                else
                                {
                                    lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                                }
                            }

                            else
                            {
                                if (txtAnoRecor.Text == (0).ToString())
                                {

                                }
                            }
                        }
                    }
                }
            }
        }

        private void registros()
        {
            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
            lancamentoDespesa.IdDesp = Convert.ToInt32(txtCodigo.Text);

            lancamentoDespesa.IdPagto = Convert.ToInt32(txtIdPagto.Text);
        }

        //Calcula Recorrência  e Parcelas
        private void Calcular(int qtde)
        {
            LancamentoDespesa_C lancamentoDespesa_C = new LancamentoDespesa_C();
            DateTime dataVencimento = txtVenc.Value;
#pragma warning disable CS0168 // A variável foi declarada, mas nunca foi usada
            DateTime dataVencimentoRecor;
#pragma warning restore CS0168 // A variável foi declarada, mas nunca foi usada
            DateTime novaDataVencimentoRecor;
            double valorTotal = Convert.ToDouble(txtValorDespRecor.Text);
            int totalParcelas = qtde;

            int iniciorecor = Convert.ToInt32(txtInicioRecor.Text);
            int contador = 0;

            /*##############################################################################################################################
                                                              GERAR RECORRÊNCIA
            ###############################################################################################################################*/

            if (cmbRecorrencia.SelectedIndex == 0)
            {
                return;
            }
            else
            {
                if (cmbTipoData.SelectedIndex == 0)
                {
                    if (int.Parse(txtInicioRecor.Text) == 0)
                    {
                        for (int i = 0; i < totalParcelas; i++)
                        {
                            contador++;
                            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                            //lancamentoDespesa.ValDesp = string.Format("{0:F}", (valorTotal));
                            lancamentoDespesa.ValDesp = valorTotal;
                            lancamentoDespesa.NumRecor = contador;
                            lancamentoDespesa.IdParc = contador;
                            lancamentoDespesa.DataVenc = dataVencimento.AddMonths(contador - 1);
                            lancamentoDespesa_C.Add(lancamentoDespesa);
                        }
                        datagridRecorrencia.AutoGenerateColumns = false;
                        datagridRecorrencia.DataSource = null;
                        datagridRecorrencia.DataSource = lancamentoDespesa_C;
                    }
                    else if (int.Parse(txtInicioRecor.Text) != 0)
                    {
                        int novaSeq;
                        contador = 0;
                        novaSeq = (Convert.ToInt32(txtInicioRecor.Text));
                        for (int i = 0; i < totalParcelas; i++)
                        {
                            contador++;
                            novaSeq++;
                            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                            //lancamentoDespesa.ValDesp = string.Format("{0:F}", (valorTotal));
                            lancamentoDespesa.ValDesp = valorTotal;
                            lancamentoDespesa.NumRecor = novaSeq - 1;
                            lancamentoDespesa.IdParc = novaSeq - 1;
                            lancamentoDespesa.DataVenc = dataVencimento.AddMonths(contador - 1);
                            lancamentoDespesa_C.Add(lancamentoDespesa);
                        }
                        datagridRecorrencia.AutoGenerateColumns = false;
                        datagridRecorrencia.DataSource = null;
                        datagridRecorrencia.DataSource = lancamentoDespesa_C;
                    }
                }
                else
                {
                    if (int.Parse(txtInicioRecor.Text) == 0)
                    {
                        return;
                    }
                    else
                    {
                        for (int i = 0; i < totalParcelas; i++)
                        {
                            contador++;
                            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();

                            //lancamentoDespesa.ValDesp = string.Format("{0:F}", (valorTotal));
                            lancamentoDespesa.ValDesp = valorTotal;
                            lancamentoDespesa.NumRecor = contador;
                            lancamentoDespesa.IdParc = contador;
                            lancamentoDespesa.DataVenc = dataVencimento.AddDays(iniciorecor * contador);
                            novaDataVencimentoRecor = lancamentoDespesa.DataVenc;
                            lancamentoDespesa_C.Add(lancamentoDespesa);
                        }
                        datagridRecorrencia.AutoGenerateColumns = false;
                        datagridRecorrencia.DataSource = null;
                        datagridRecorrencia.DataSource = lancamentoDespesa_C;
                    }
                }
            }
            #region gerar parcelas
            /*##############################################################################################################################
                                                              GERAR PARCELAS
            ###############################################################################################################################*/

            //else if (cmbTipoData.SelectedIndex == 0 && cmbRecorrencia.SelectedIndex == 0)
            //{
            //    return;
            //}
            //else
            //{
            //    if (int.Parse(txtInicioRecor.Text) == 0)
            //    {

            //        for (int i = 0; i < totalParcelas; i++)
            //        {
            //            contador++;
            //            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
            //            if (lancamentoDespesa.ValDesp > 0)
            //            {
            //                lancamentoDespesa.ValDesp = valorTotal;
            //                double convert = Convert.ToDouble(lancamentoDespesa.ValDesp);
            //                //lancamentoDespesa.ValDesp = string.Format("{0:F}", (convert / qtde));
            //                lancamentoDespesa.ValDesp = convert / qtde;
            //            }
            //            lancamentoDespesa.NumParc = contador;
            //            lancamentoDespesa.IdParc = contador;
            //            lancamentoDespesa.DataVenc = dataVencimento.AddMonths(contador - 1);

            //            lancamentoDespesa_C.Add(lancamentoDespesa);
            //        }
            //        datagridRecorrencia.AutoGenerateColumns = false;
            //        datagridRecorrencia.DataSource = null;
            //        datagridRecorrencia.DataSource = lancamentoDespesa_C;
            //    }
            //    else if (int.Parse(txtInicioRecor.Text) != 0)
            //    {
            //        int novaSeq;
            //        contador = 0;
            //        novaSeq = (Convert.ToInt32(txtInicioRecor.Text));

            //        for (int i = 0; i < totalParcelas; i++)
            //        {
            //            contador++;
            //            novaSeq++;
            //            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
            //            if (lancamentoDespesa.ValDesp > 0)
            //            {
            //                lancamentoDespesa.ValDesp = valorTotal;
            //                double convert = Convert.ToDouble(lancamentoDespesa.ValDesp);
            //                //lancamentoDespesa.ValDesp = string.Format("{0:F}",(convert / qtde));
            //                lancamentoDespesa.ValDesp = convert / qtde;
            //            }
            //            lancamentoDespesa.NumParc = novaSeq - 1;
            //            lancamentoDespesa.IdParc = novaSeq - 1;
            //            lancamentoDespesa.DataVenc = dataVencimento.AddMonths(contador - 1);
            //            lancamentoDespesa_C.Add(lancamentoDespesa);
            //        }
            //        datagridRecorrencia.AutoGenerateColumns = false;
            //        datagridRecorrencia.DataSource = null;
            //        datagridRecorrencia.DataSource = lancamentoDespesa_C;
            //    }
            //}
            #endregion
        }

        private void pcrVerificarCampos()
        {
            // String que representará todos os campos em branco.
            string campos = "";
            foreach (Control controle in this.Controls)
            {
                // Coloquei para também aceitar RichTextBox, por isso se lembre dos parênteses, sem eles só será analisado os RichTextBox.
                if ((controle is TextBox || controle is RichTextBox || controle is ComboBox) && string.IsNullOrEmpty(controle.Text))
                {
                    // Aqui será adicionado o nome da entrada em branco e a vírgula.
                    campos += controle.Name + ", ";
                }
            }
            // Modificadores da mensagem que será mostrada para o usuário.
            campos = campos.Substring(0, campos.Length - 2);
            int x = campos.LastIndexOf(',');
            campos = campos.Remove(x, 1);
            campos = campos.Insert(x, " e");

            // E finalmente a MessageBox é exibida para o usuário.
            MFMessageBox.Show(string.Format("Por favor preencha o(s) campo(s) {0}.", campos));
            // Recomendo que use string.Format ao invés de usar +, pois assim seu programa rodará mais fluidamente.
        }

        private bool ValidaCampos()
        {
            if (txtCodDesp.Text == "")
            {
                MFMessageBox.Show("O campo Despesa é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPesquisaDesp.Focus();
                return false;
            }

            if (txtCodComp.Text == "")
            {
                MFMessageBox.Show("O campo Comprador é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPesquisaComp.Focus();
                return false;
            }

            if (txtValor.Text == "0,00")
            {
                MFMessageBox.Show("O campo Valor é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtValor.Focus();
                return false;
            }

            if (cmbPagamento.SelectedIndex == 1 && txtCodPagto1.Text == "")
            {
                MFMessageBox.Show("O campo Forma de Pagamento 1 é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPesquisaPagto1.Focus();
                return false;
            }

            if (cmbPagamento.SelectedIndex == 1 && txtCodPagto2.Text == "" && txtValPagto2.Text != "0,00")
            {
                MFMessageBox.Show("O campo Forma de Pagamento 2 é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPesquisaPagto2.Focus();
                return false;
            }

            if (cmbPagamento.SelectedIndex == 1 && txtCodPagto3.Text == "" && txtValPagto3.Text != "0,00")
            {
                MFMessageBox.Show("O campo Forma de Pagamento 3 é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPesquisaPagto3.Focus();
                return false;
            }

            if (cmbPagamento.SelectedIndex == 1 && txtDataPagto.Text == "")
            {
                MFMessageBox.Show("O campo Data de Pagamento é Obrigatório quando a despesa está como Pago 'Sim'!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDataPagto.Focus();
                return false;
            }

            if (txtValPagto1.Text == "" || txtValPagto1.Text == "0,00" && cmbPagamento.SelectedIndex == 1)
            {
                MFMessageBox.Show("Valor não pode ser 0,00, Verifique!!!", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            return true;
        }

        private bool ValidaValores()
        {
#pragma warning disable CS0168 // A variável foi declarada, mas nunca foi usada
            double valorDesp, juros, desconto, valor1, valor2, valor3, valorPagamento, valorCalculado;
#pragma warning restore CS0168 // A variável foi declarada, mas nunca foi usada

            valorDesp = Convert.ToDouble(txtValor.Text);
            juros = Convert.ToDouble(txtJuros.Text);
            desconto = Convert.ToDouble(txtDesconto.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);
            valor2 = Convert.ToDouble(txtValPagto2.Text);
            valor3 = Convert.ToDouble(txtValPagto3.Text);
            valorCalculado = valorDesp + juros - desconto;

            if (valor1 == valorCalculado)
            {
                MFMessageBox.Show("Valor Total para pagamento já Preenchido.", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (valor1 + valor2 == valorCalculado)
            {
                MFMessageBox.Show("Valor Total para pagamento já Preenchido.", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (valor1 + valor2 + valor3 == valorCalculado)
            {
                MFMessageBox.Show("Valor Total para pagamento já Preenchido.", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            return true;
        }

        private bool ValidaValoresPago()
        {
            double valorDesp, juros, desconto, valor1, valor2, valor3, valorPagamento, valorCalculado;

            valorDesp = Convert.ToDouble(txtValor.Text);
            juros = Convert.ToDouble(txtJuros.Text);
            desconto = Convert.ToDouble(txtDesconto.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);
            valor2 = Convert.ToDouble(txtValPagto2.Text);
            valor3 = Convert.ToDouble(txtValPagto3.Text);
            valorPagamento = valor1 + valor2 + valor3;
            valorCalculado = Math.Round((valorDesp + juros - desconto), 2);

            if (cmbPagamento.SelectedIndex == 1)
            {
                if ((valorPagamento - valorCalculado < 0) && desconto == 0)
                {
                    MFMessageBox.Show("O valor preenchido é menor que o Valor para pagamento, Verifique!!!", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }

                if ((valorPagamento - valorCalculado > 0) && juros == 0)
                {
                    MFMessageBox.Show("O valor preenchido é maior que o Valor para pagamento, Verifique!!!", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return false;
                }
            }
            return true;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;

            if (ValidaCampos() == false)
            {
                CalculoSomaPagto();
                return;
            }

            if (ValidaValoresPago() == false)
            {
                CalculoSomaPagto();
                return;
            }

            CalculoSomaPagto();

            if (txtValorPago.Text == "")
            {
                txtValorPago.Text = txtValor.Text;
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                InserirAlterarDesp(lancamentoDespesa);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InserirAlterarDesp(lancamentoDespesa);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InserirAlterarDesp(lancamentoDespesa);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Replicar)
            {
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                InserirAlterarDesp(lancamentoDespesa);
            }

        }

        private void Cancelar()
        {
            if (txtDescricao.Text != "" && btnCancelar.Text != "       Fechar")
            {
                DialogResult resultado = MFMessageBox.Show("Os dados informados não foram salvos, deseja sair da tela?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.No)
                {
                    return;
                }
                else
                {
                    Close();
                    this.DialogResult = DialogResult.No;
                }
            }

            else
            {
                Close();
                this.DialogResult = DialogResult.No;
            }
        }

        public void Excluir()
        {
            int codigo = Convert.ToInt32(txtCodigo.Text);
            int pagto = Convert.ToInt32(txtIdPagto.Text);
            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
            LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
            PagamentoDespesa_N pagamentoDespesa_N = new PagamentoDespesa_N(cx);
            lancamentoDespesa.IdDesp = Convert.ToInt32(txtCodigo.Text);
            lancamentoDespesa.IdPagto = Convert.ToInt32(txtIdPagto.Text);
            DialogResult = MFMessageBox.Show("Deseja Excluir o Registros ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (DialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    pagamentoDespesa_N.ExcluirPagto(pagto);
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível Excluir Pagamento Despesa. Detalhes: " + lancamentoDespesa.IdDesp + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    lancamentoDespesa_N.Excluir(codigo);
                    MFMessageBox.Show("Resgistro " + lancamentoDespesa.IdDesp + " excluído! ", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cx.TerminarTransacao();
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível Excluir o Lançamento da Despesa. Detalhes: " + "Código: " + lancamentoDespesa.IdDesp + "  " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cx.CancelarTransacao();
                    return;
                }
            }
        }

        public void ExcluirTodos(int tipo)
        {

            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            int codigo = Convert.ToInt32(txtCodigo.Text);
            int pagto = Convert.ToInt32(txtIdPagto.Text);
            int seqLancPagto = Convert.ToInt32(txtSeqLancPagto.Text);
            string lancamentos = "";
            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
            LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
            PagamentoDespesa_N pagamentoDespesa_N = new PagamentoDespesa_N(cx);
            lancamentoDespesa.IdDesp = Convert.ToInt32(txtCodigo.Text);
            lancamentoDespesa.IdPagto = Convert.ToInt32(txtIdPagto.Text);
            DialogResult = MFMessageBox.Show("Deseja Excluir os Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (DialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    if (tipo == 0)
                    {
                        pagamentoDespesa_N.ExcluirTodosPagto(seqLancPagto);
                    }
                    else
                    {
                        List<LancamentoDespesa> lancamentoDespesaList = new List<LancamentoDespesa>();
                        lancamentoDespesaList = pagamentoDespesa_N.LancamentosNaoPagos(seqLancPagto);
                        if (lancamentoDespesaList.Count > 0)
                        {
                            foreach (LancamentoDespesa listaDespesas in lancamentoDespesaList)
                            {
                                lancamentos += "'" + listaDespesas.IdDesp.ToString() + "' ,";

                            }
                            lancamentos = lancamentos.Substring(0, lancamentos.Length - 1);
                            //int x = lancamentos.LastIndexOf('"');
                            //if (x > 0)
                            //{
                            //    lancamentos = lancamentos.Remove(x, 1);
                            //}
                        }
                        pagamentoDespesa_N.ExcluirTodosNaoPago(seqLancPagto);
                    }
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível Excluir Pagamento Despesa. Detalhes: " + lancamentoDespesa.IdDesp + " " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                try
                {
                    lancamentoDespesa_N.ExcluirTodos(seqLancPagto, tipo, lancamentos);
                    MFMessageBox.Show("Resgistros excluídos com sucesso! ", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cx.TerminarTransacao();
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível Excluir o Lançamento da Despesa. Detalhes: " + "Código: " + lancamentoDespesa.IdDesp + "  " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cx.CancelarTransacao();
                    return;
                }
            }
        }

        private string CalculoValorPago()
        {
            double valorDesp, valorDesc, valorJuros, valorTotal;
            valorDesp = Convert.ToDouble(txtValor.Text);
            valorDesc = Convert.ToDouble(txtDesconto.Text);
            valorJuros = Convert.ToDouble(txtJuros.Text);
            valorTotal = valorDesp + valorJuros - valorDesc;
            return txtValorPago.Text = string.Format("{0:F}", valorTotal);
        }

        private void CalculoFormaPagto()
        {
            double valorDesp, valorJuros, valorDesc, valor1, valor2, valor3, valorTotal;
            valorDesp = Convert.ToDouble(txtValor.Text);
            valorJuros = Convert.ToDouble(txtJuros.Text);
            valorDesc = Convert.ToDouble(txtDesconto.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);
            valorTotal = valorDesp + valorJuros - valorDesc;

            if (txtValPagto3.Visible == false)
            {
                valor2 = valorTotal - valor1;

                txtValPagto2.Text = string.Format("{0:F}", valor2);
            }

            else
            {
                valor2 = Convert.ToDouble(txtValPagto2.Text);

                valor3 = valorTotal - valor1 - valor2;

                txtValPagto3.Text = string.Format("{0:F}", valor3);
            }
            CalculoSomaPagto();
        }

        private void CalculoSomaPagto()
        {
            double valorDesp, valor1, valor2, valor3, total;
            valorDesp = Convert.ToDouble(txtValor.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);
            valor2 = Convert.ToDouble(txtValPagto2.Text);
            valor3 = Convert.ToDouble(txtValPagto3.Text);
            total = valor1 + valor2 + valor3;
            txtSomaPagto.Text = string.Format("{0:F}", total);
            total = Convert.ToDouble("0,00");
        }

        private void CalculoSubtracaoPagto()
        {
            double valorDesp, valor1, valor2, valor3, total;
            valorDesp = Convert.ToDouble(txtValor.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);
            valor2 = Convert.ToDouble(txtValPagto2.Text);
            valor3 = Convert.ToDouble(txtValPagto3.Text);
            total = valor1 - valor2 - valor3;
            txtSomaPagto.Text = string.Format("{0:F}", total);
            total = Convert.ToDouble("0,00");
        }

        private void PesquisaDespesa()
        {
            frmSelecionarDespesa selecionarDespesa = new frmSelecionarDespesa(AcaoNaTela.Null, conexao);
            selecionarDespesa.btnAlterar.Visible = false;
            selecionarDespesa.btnCosultar.Visible = false;
            selecionarDespesa.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            selecionarDespesa.btnImprimir.Visible = false;
            DialogResult resultado = selecionarDespesa.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                Despesa despesaSelecao;
                int id = selecionarDespesa.despesaSelecionada.IdDesp;
                txtCodDesp.Text = id.ToString();
                txtDespesa.Text = selecionarDespesa.despesaSelecionada.DescDesp;
                txtCodCat.Text = selecionarDespesa.despesaSelecionada.IdCategoria.ToString();
                txtCatDesp.Text = selecionarDespesa.despesaSelecionada.DescCategoria;
                txtCodComp.Text = selecionarDespesa.despesaSelecionada.IdComprador.ToString();
                txtComprador.Text = selecionarDespesa.despesaSelecionada.DescComprador;
                despesaSelecao = selecionarDespesa.despesaSelecionada;
                txtDescricao.Text = txtDespesa.Text;
            }
        }

        private void PesquisaComprador()
        {
            frmSelecionarComprador selecionarComprador = new frmSelecionarComprador(conexao);
            selecionarComprador.btnAlterar.Visible = false;
            selecionarComprador.btnCosultar.Visible = false;
            selecionarComprador.btnExcluir.Visible = false;
            //selecionarComprador.btnnovo.Visible = false;
            selecionarComprador.btnImprimir.Visible = false;
            DialogResult resultado = selecionarComprador.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                Comprador compradorSelecao;
                int id = selecionarComprador.compradorSelecionado.IdComp;
                txtCodComp.Text = id.ToString();
                txtComprador.Text = selecionarComprador.compradorSelecionado.NomComp;
                compradorSelecao = selecionarComprador.compradorSelecionado;
            }
        }

        private void PesquisaFormaPagto(TextBox txt, TextBox cod)
        {
            frmSelecionarFormaPagto selecionarPagto = new frmSelecionarFormaPagto(AcaoNaTela.Null, conexao);
            selecionarPagto.btnAlterar.Visible = false;
            selecionarPagto.btnCosultar.Visible = false;
            selecionarPagto.btnExcluir.Visible = false;
            //selecionarPagto.btnnovo.Visible = false;
            selecionarPagto.btnImprimir.Visible = false;
            DialogResult resultado = selecionarPagto.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                FormaPagamento_M pagtoSelecao;
                int id = selecionarPagto.formaPagamentoSelecionado.CodPagto;

                cod.Text = id.ToString();
                txt.Text = selecionarPagto.formaPagamentoSelecionado.NomPagto;
                pagtoSelecao = selecionarPagto.formaPagamentoSelecionado;
            }
        }

        private void LerCodigo(int codigopagto)
        {
            //FormaPagamento_M formaPagamento_M = new FormaPagamento_M();
            //FormaPagamento_A formaPagamento_A = new FormaPagamento_A(conexao);
            //formaPagamento_A.CarregaCodFormaPagamento(codigopagto);
            //txtCodPagto1.Text = formaPagamento_M.CodPagto.ToString();
            //txtPagto1.Text = formaPagamento_M.NomPagto;

        }

        private string dataAtual()
        {
            string dataAtual = DateTime.Now.ToShortDateString();
            return dataAtual;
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
        public int QtdeDias()
        {
            DateTime DataFinal = Convert.ToDateTime(txtDataFimRecor.Text);
            return (int)DataFinal.Subtract(Convert.ToDateTime(txtVenc.Text)).TotalDays;
        }

        private void cmbRecorrencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
            if (cmbRecorrencia.SelectedIndex == 0)
            {
                btnGerarRecorrencia.Visible = false;
                lblInicioRecor.Visible = false;
                txtInicioRecor.Visible = false;
                lblFimRecor.Visible = false;
                txtFimRecor.Visible = false;
                lblAnoRecor.Visible = false;
                txtAnoRecor.Visible = false;
                lblRecor.Visible = false;
                txtQtdeRecor.Visible = false;
                lblNumRecor.Visible = false;
                lblRecorrencia.Visible = false;
                pnlParcela.Visible = false;
                datagridRecorrencia.DataSource = null;
            }

            else if (cmbRecorrencia.SelectedIndex == 1)
            {
                if (txtValor.Text != "0,00")
                {
                    txtValorDespRecor.Text = txtValor.Text;
                }

                if (pnlParcela.Visible == true)
                {
                    btnGravar.Visible = false;
                    btnCancelar.Visible = false;
                }
                btnGerarRecorrencia.Visible = true;
                lblInicioRecor.Visible = true;
                txtInicioRecor.Visible = true;
                lblFimRecor.Visible = true;
                txtFimRecor.Visible = true;
                //lblAnoRecor.Visible = true;
                //txtAnoRecor.Visible = true;
                lblRecor.Visible = true;
                txtQtdeRecor.Visible = true;
                lblRecorrencia.Visible = true;
                lblNumRecor.Visible = true;
                lblRecorrencia.Text = "Recorrência: " + lancamentoDespesa.NumRecor;
                pnlParcela.Visible = true;
                datagridRecorrencia.Columns[1].Visible = true;
                datagridRecorrencia.Columns[2].Visible = false;
            }
        }

        private void cmbTipoData_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnGerarRecorrencia.Visible = true;
            lblInicioRecor.Visible = true;
            txtInicioRecor.Visible = true;
            lblRecor.Visible = true;
            txtQtdeRecor.Visible = true;

            cmbTipoData.TabIndex = 0;
            cmbTipoRecor.SelectedIndex = 0;
            txtValorDespRecor.TabIndex = 10;
            btnGerarRecorrencia.TabIndex = 11;
            btnSair.TabIndex = 12;

            if (txtValor.Text != "0,00")
            {
                txtValorDespRecor.Text = txtValor.Text;
            }

            if (cmbTipoData.SelectedIndex == 0)
            {
                //lblAnoRecor.Visible = true;
                lblFimRecor.Visible = true;

                //txtAnoRecor.Visible = true;
                txtFimRecor.Visible = true;
                txtDataFimRecor.Visible = false;

                txtAnoRecor.TabStop = true;
                txtFimRecor.TabStop = true;

                txtInicioRecor.TabIndex = 2;
                txtFimRecor.TabIndex = 3;
                txtQtdeRecor.TabIndex = 1;
                txtAnoRecor.TabIndex = 4;

                lblRecor.Location = new Point(264, 23);
                lblInicioRecor.Location = new Point(367, 23);
                lblFimRecor.Location = new Point(470, 23);

                txtQtdeRecor.Location = new Point(266, 52);
                txtInicioRecor.Location = new Point(371, 52);
                txtDataFimRecor.Location = new Point(474, 52);

            }

            else if (cmbTipoData.SelectedIndex == 1)
            {

                lblAnoRecor.Visible = false;
                lblFimRecor.Visible = true;

                txtAnoRecor.Visible = false;
                txtFimRecor.Visible = false;
                txtDataFimRecor.Visible = true;

                txtDataFimRecor.Enabled = true;

                lblInicioRecor.Text = "Qtde. Dias";

                txtAnoRecor.TabStop = false;
                txtFimRecor.TabStop = false;

                txtInicioRecor.TabIndex = 2;
                txtDataFimRecor.TabIndex = 1;
                txtQtdeRecor.TabIndex = 3;

                lblFimRecor.Location = new Point(264, 23);
                lblInicioRecor.Location = new Point(397, 23);
                lblRecor.Location = new Point(500, 23);

                txtDataFimRecor.Location = new Point(266, 52);
                txtInicioRecor.Location = new Point(401, 52);
                txtQtdeRecor.Location = new Point(504, 52);
            }
        }

        private void cmbPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPagamento.SelectedIndex == 0)
            {
                lblCodPagto1.Visible = false;
                txtCodPagto1.Visible = false;
                lblFormaPagto1.Visible = false;
                txtPagto1.Visible = false;
                btnPesquisaPagto1.Visible = false;
                txtSifrao1.Visible = false;
                txtValPagto1.Visible = false;
                btnAddDesp1.Visible = false;
                btnDelDesp1.Visible = false;
                lblSomaPagto.Visible = false;
                txtSomaPagto.Visible = false;
                txtSifraoSomaPagto.Visible = false;
                txtDataPagto.Text = null;
            }
            else
            {
                lblSomaPagto.Visible = true;
                txtSomaPagto.Visible = true;
                txtCodPagto1.Text = "";
                txtPagto1.Text = "";
                if (acaoNaTelaSelecionada == AcaoNaTela.Inserir && cmbTipoData.SelectedIndex == 1)
                {
                    txtValPagto1.Text = valParRecor;
                }
                else
                {
                    txtValPagto1.Text = CalculoValorPago();
                }
                txtDataPagto.Text = DateTime.Now.ToShortDateString();
                lblCodPagto1.Visible = true;
                txtCodPagto1.Visible = true;
                lblFormaPagto1.Visible = true;
                txtPagto1.Visible = true;
                btnPesquisaPagto1.Visible = true;
                txtSifrao1.Visible = true;
                txtValPagto1.Visible = true;
                btnAddDesp1.Visible = true;
                btnDelDesp1.Visible = true;
                txtSifraoSomaPagto.Visible = true;
            }
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValor);
        }

        private void txtDesconto_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtDesconto);
        }

        private void txtJuros_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtJuros);
        }

        private void txtValPagto1_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValPagto1);
        }

        private void txtValPagto2_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValPagto2);
        }

        private void txtValPagto3_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValPagto3);
        }

        private void txtContador_TextChanged(object sender, EventArgs e)
        {
            if (int.Parse(txtInicioRecor.Text) == 0)
            {
                txtContador.Text = (0).ToString();
            }

            else
            {
                txtContador.Text = txtInicioRecor.Text;
            }
        }

        private void txtSomaPagto_TextChanged(object sender, EventArgs e)
        {
            CalculoSomaPagto();
        }

        private void txtDataPagto_TextChanged(object sender, EventArgs e)
        {
            CalculoSomaPagto();
        }

        private void txtValorDespRecor_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValorDespRecor);
        }

        private void txtValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDesconto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtJuros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDataPagto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsNumber(e.KeyChar) == true)
            {
                switch (txtDataPagto.TextLength)
                {
                    case 0:
                        txtDataPagto.Text = "";
                        break;
                    case 2:
                        txtDataPagto.Text = txtDataPagto.Text + "/";
                        txtDataPagto.SelectionStart = 4;
                        break;
                    case 5:
                        txtDataPagto.Text = txtDataPagto.Text + "/";
                        txtDataPagto.SelectionStart = 9;
                        break;
                }
            }
            if (Char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtValor_Leave(object sender, EventArgs e)
        {
            CalculoValorPago();
            // txtValPagto1.Text = txtValor.Text;
        }

        private void txtDesconto_Leave(object sender, EventArgs e)
        {
            CalculoValorPago();
        }

        private void txtJuros_Leave(object sender, EventArgs e)
        {
            CalculoValorPago();
        }

        private void txtValPagto1_Leave(object sender, EventArgs e)
        {
            CalculoSomaPagto();
        }

        private void txtValPagto2_Leave(object sender, EventArgs e)
        {
            CalculoSomaPagto();
        }

        private void txtValPagto3_Leave(object sender, EventArgs e)
        {
            CalculoSomaPagto();
        }

        private void txtDataPagto_Leave(object sender, EventArgs e)
        {
            if (cmbPagamento.Text == "Sim")
            {
                if (IsDate(txtDataPagto.Text) == false)
                {
                    MFMessageBox.Show("Data Inválida, informe uma data Válida! ");
                    txtDataPagto.Focus();
                }
            }

            return;
        }

        private void txtQtdeRecor_Leave(object sender, EventArgs e)
        {
            if (txtInicioRecor.Text == (0).ToString())
            {
                txtFimRecor.Text = txtQtdeRecor.Text;

            }
            else
            {
                int qtde = Convert.ToInt32(txtQtdeRecor.Text);
                int ini = Convert.ToInt32(txtInicioRecor.Text);
                int fim = Convert.ToInt32(txtFimRecor.Text);
                txtFimRecor.Text = (ini + qtde - 1).ToString();
            }
        }

        private void txtInicioRecor_Leave(object sender, EventArgs e)
        {
            if (txtInicioRecor.Text == (0).ToString())
            {
                txtFimRecor.Text = txtQtdeRecor.Text;
            }
            else
            {
                //txtFimRecor.Text = txtFimRecor.Text;
                int qtde = Convert.ToInt32(txtQtdeRecor.Text);
                int ini = Convert.ToInt32(txtInicioRecor.Text);
                int fim = Convert.ToInt32(txtFimRecor.Text);
                txtFimRecor.Text = (ini + qtde - 1).ToString();
            }
        }

        private void txtVenc_Leave(object sender, EventArgs e)
        {
            txtDataPagto.Text = txtVenc.Text;
        }

        private void txtData_Leave(object sender, EventArgs e)
        {
            txtVenc.Text = txtData.Text;
        }

        private void txtValorPago_Leave(object sender, EventArgs e)
        {
            CalculoValorPago();
            txtValPagto1.Text = txtValorPago.Text;
        }

        private void btnGerarRecorrencia_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtQtdeRecor.Text))
            {
                if (int.Parse(txtQtdeRecor.Text) <= 0 || int.Parse(txtQtdeRecor.Text) == 1)
                {
                    MFMessageBox.Show("A Quantidade de recorrência deve ser maior que 1.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtQtdeRecor.Focus();
                    return;
                }
            }
            else
            {
                MFMessageBox.Show("A Quantidade de recorrência deve ser maior que 1.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (txtValorDespRecor.Text == "0,00")
            {
                MFMessageBox.Show("Não é permitido " + cmbRecorrencia.Text + " com valor 0,00.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtValor.Focus();
                return;
            }
            Calcular(Convert.ToInt32(txtQtdeRecor.Text));
            //pnlParcela.Visible = true;
            btnGravar.Visible = false;
            //btnGerarRecorrencia.Visible = false;
            btnCancelar.Visible = false;
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnExcluirTodos_Click(object sender, EventArgs e)
        {
            int todos = 0;
            ExcluirTodos(todos);
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            LancamentoDespesa lancTeste = new LancamentoDespesa();
            pnlParcela.Visible = false;
            btnGravar.Visible = true;
            btnGerarRecorrencia.Visible = true;
            btnCancelar.Visible = true;
            if (txtValor.Text == "0,00" && txtValorDespRecor.Text != "0,00" && datagridRecorrencia.DataSource != null)
            {
                txtValor.Text = txtValorDespRecor.Text;
            }

            if (txtValor.Text == "0,00" && txtValorDespRecor.Text != "0,00" && datagridRecorrencia.DataSource != null)
            {
                txtValor.Text = txtValorDespRecor.Text;
            }

            if (datagridRecorrencia.DataSource == null)
            {
                txtQtdeRecor.Text = (0).ToString();
                txtValorDespRecor.Text = "0,00";
                cmbRecorrencia.SelectedIndex = 0;
                txtValor.Focus();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void btnPesquisaDesp_Click(object sender, EventArgs e)
        {
            PesquisaDespesa();
        }

        private void btnPesquisaComp_Click(object sender, EventArgs e)
        {
            PesquisaComprador();
        }

        private void btnPesquisaPagto1_Click_1(object sender, EventArgs e)
        {
            PesquisaFormaPagto(txtPagto1, txtCodPagto1);
        }

        private void btnPesquisaPagto2_Click(object sender, EventArgs e)
        {
            PesquisaFormaPagto(txtPagto2, txtCodPagto2);
        }

        private void btnPesquisaPagto3_Click(object sender, EventArgs e)
        {
            PesquisaFormaPagto(txtPagto3, txtCodPagto3);
        }

        private void btnAddDesp1_Click_1(object sender, EventArgs e)
        {

            if (ValidaValores() == false) return;
            if (txtCodPagto1.Text == "")
            {
                MFMessageBox.Show("Informar Forma de Pagamento 1 antes de adicionar Forma de Pagamento 2", "Validação de Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnPesquisaPagto1.Focus();
                return;
            }
            if (txtValPagto1.Text == txtValor.Text)
            {
                MFMessageBox.Show("Valor Total da Despesa já Preenchido.", "Validação de Valores", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            lblCodPagto2.Visible = true;
            txtCodPagto2.Visible = true;
            lblFormaPagto2.Visible = true;
            txtPagto2.Visible = true;
            btnPesquisaPagto2.Visible = true;
            btnAddDesp2.Visible = true;
            btnDelDesp2.Visible = true;
            txtSifrao2.Visible = true;
            txtValPagto2.Visible = true;
            CalculoFormaPagto();
        }

        private void btnAddDesp2_Click(object sender, EventArgs e)
        {
            if (ValidaValores() == false) return;
            if (txtCodPagto2.Text == "")
            {
                MFMessageBox.Show("Informar Forma de Pagamento 2 antes de adicionar Forma de Pagamento 3", "Validação de Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnPesquisaPagto2.Focus();
                return;
            }
            lblCodPagto3.Visible = true;
            txtCodPagto3.Visible = true;
            lblFormaPagto3.Visible = true;
            txtPagto3.Visible = true;
            btnPesquisaPagto3.Visible = true;
            btnDelDesp3.Visible = true;
            txtSifrao3.Visible = true;
            txtValPagto3.Visible = true;
            CalculoFormaPagto();
        }

        private void btnDelDesp1_Click(object sender, EventArgs e)
        {
            //if (txtCodPagto2.Text == "")
            //{
            //    MFMessageBox.Show("Informar Forma de Pagamento 2 antes de Remover Forma de Pagamento 1", "Validação de Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    return;
            //}

            if (txtValPagto2.Text != "0,00" || txtValPagto3.Text != "0,00")
            {
                MFMessageBox.Show("Não é permitido Excluir Pagamento 1 quando Pagamento 2 ou 3 estiver preenchido!!", "Validação de Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            txtCodPagto1.Text = "";
            txtPagto1.Text = "";
            lblCodPagto1.Visible = false;
            txtCodPagto1.Visible = false;
            lblFormaPagto1.Visible = false;
            txtPagto1.Visible = false;
            btnPesquisaPagto1.Visible = false;
            txtSifrao1.Visible = false;
            txtValPagto1.Visible = false;
            txtValPagto1.Text = "0,00";
            btnAddDesp1.Visible = false;
            btnDelDesp1.Visible = false;
            //CalculoSubtracaoPagto();
            CalculoSomaPagto();
            cmbPagamento.SelectedIndex = 0;
        }

        private void btnDelDesp2_Click(object sender, EventArgs e)
        {
            if (txtValPagto3.Text != "0,00")
            {
                MFMessageBox.Show("Não é permitido Excluir Pagamento 2 quando Pagamento 3 estiver preenchido!!", "Validação de Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            txtCodPagto2.Text = "";
            txtPagto2.Text = "";
            txtValPagto2.Text = "0,00";
            lblCodPagto2.Visible = false;
            txtCodPagto2.Visible = false;
            lblFormaPagto2.Visible = false;
            txtPagto2.Visible = false;
            btnPesquisaPagto2.Visible = false;
            txtSifrao2.Visible = false;
            txtValPagto2.Visible = false;
            btnAddDesp2.Visible = false;
            btnDelDesp2.Visible = false;
            txtValPagto1.Text = txtValor.Text;
            CalculoSomaPagto();

        }

        private void btnDelDesp3_Click(object sender, EventArgs e)
        {
            txtCodPagto3.Text = "";
            txtPagto3.Text = "";
            txtValPagto3.Text = "0,00";
            lblCodPagto3.Visible = false;
            txtCodPagto3.Visible = false;
            lblFormaPagto3.Visible = false;
            txtPagto3.Visible = false;
            btnPesquisaPagto3.Visible = false;
            txtSifrao3.Visible = false;
            txtValPagto3.Visible = false;
            btnDelDesp3.Visible = false;
            double valorReceb, valor1, valor2, valor3, total;
            valorReceb = Convert.ToDouble(txtValor.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);
            valor2 = Convert.ToDouble(txtValPagto2.Text);
            valor3 = Convert.ToDouble(txtValPagto3.Text);
            total = valorReceb - valor1;
            txtValPagto2.Text = string.Format("{0:F}", total);
            txtSomaPagto.Text = string.Format("{0:F}", total);
            total = Convert.ToDouble("0,00");
            CalculoSomaPagto();
        }

        private void frmLancamentoDespesa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                txtDataPagto.Text = dataAtual();
            }
        }

        private void txtDataFimRecor_Leave(object sender, EventArgs e)
        {
            txtInicioRecor.Text = QtdeDias().ToString();
        }

        private void btnExcluirNaoPagas_Click(object sender, EventArgs e)
        {
            int naoPagos = 1;
            ExcluirTodos(naoPagos);
        }

        private void cmbTipoRecor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoRecor.SelectedIndex == 0)
            {
                lblTipoDataRecor.Text = "Tipo Data Recor.";
                lblInicioRecor.Text = "Início Recor.";
                lblFimRecor.Text = "Fim Recor.";
                lblRecor.Text = "Qtde. Recor.";
                lblPainelGrid.Text = "Recorrências Geradas";
                btnGerarRecorrencia.Text = "Gerar Recorrências";
                lblAnoRecor.Visible = false;
                txtAnoRecor.Visible = false;
            }
            else
            {
                lblTipoDataRecor.Text = "Tipo Data Parc.";
                lblInicioRecor.Text = "Inicio Parc.";
                lblFimRecor.Text = "Fim Parc.";
                lblRecor.Text = "Qtde. Parc.";
                lblPainelGrid.Text = "Parcelas Geradas";
                btnGerarRecorrencia.Text = "Gerar Parcelas";
                lblAnoRecor.Visible = true;
                txtAnoRecor.Visible = true;
            }

        }
    }
}
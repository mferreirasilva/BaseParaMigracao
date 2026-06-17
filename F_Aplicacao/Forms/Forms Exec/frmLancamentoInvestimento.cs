using C_Acesso_a_Dados;
using C_Modelo;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Consultas;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmLancamentoInvestimento : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        //string valParRecor;
        //DateTime dataVencParRecor;
        private ConexaoDados conexao;
        LancamentoInvestimento movtoInvestimento = new LancamentoInvestimento();


        public frmLancamentoInvestimento(AcaoNaTela acaoNaTela, LancamentoInvestimento lancamentoInvestimento, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            txtDtResgate.MaxLength = 10;
            txtDescricao.MaxLength = 50;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Lancamento Investimento";
                ActiveControl = txtData;
                Iniciar();
                cmbRecor.SelectedIndex = 0;
                cmbDespesa.SelectedIndex = 0;
                cmbRisco.SelectedIndex = -1;
                cmbIdx.SelectedIndex = -1;
                btnMovInv.Visible = false;
                cmbMoeda.SelectedIndex = 0;
                cmbDespesa.SelectedIndex = 1;
                btnPesquisaDesp.Enabled = true;
                btnPesquisaComp.Enabled = true;
                btnPesquisaPagto1.Enabled = true;

            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Lancamento Investimento";
                Iniciar();
                CarregarTela(lancamentoInvestimento);
                cmbRecor.Enabled = false;
                //pnlParcela.Visible = false;
                Iniciar();
                ActiveControl = txtDescricao;
                if (cmbDespesa.SelectedIndex == 1)
                {
                    cmbDespesa.Enabled = false;
                    btnPesquisaDesp.Enabled = true;
                    btnPesquisaComp.Enabled = true;
                    btnPesquisaPagto1.Enabled = true;
                }
                else
                {
                    btnPesquisaDesp.Enabled = false;
                    btnPesquisaComp.Enabled = false;
                    btnPesquisaPagto1.Enabled = false;
                }

            }

            else if (acaoNaTela == AcaoNaTela.Excluir)
            {
                this.Text = "Excluir Lancamento Investimento";
                ParametrosExcluirConsultar(lancamentoInvestimento);
                //pnlParcela.Visible = false;
                ActiveControl = txtDescricao;
                btnPesquisaDesp.Enabled = false;
                btnPesquisaComp.Enabled = false;
                btnPesquisaPagto1.Enabled = false;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Lancamento Investimento";
                ParametrosExcluirConsultar(lancamentoInvestimento);
                //pnlParcela.Visible = false;
                ActiveControl = txtDescricao;
                btnPesquisaDesp.Enabled = false;
                btnPesquisaComp.Enabled = false;
                btnPesquisaPagto1.Enabled = false;
            }

            else if (acaoNaTela == AcaoNaTela.Null)
            {
                this.Text = "Lancamento Investimento";
                //pnlParcela.Visible = false;
                ActiveControl = txtDescricao;
                btnPesquisaDesp.Enabled = false;
                btnPesquisaComp.Enabled = false;
                btnPesquisaPagto1.Enabled = false;
            }

            else if (acaoNaTela == AcaoNaTela.Replicar)
            {
                this.Text = "Replicar Lancamento Investimento";
                CarregarTela(lancamentoInvestimento);
                Iniciar();
                ActiveControl = txtData;
                ActiveControl = txtData;
                cmbRecor.SelectedIndex = 0;
                cmbRisco.SelectedIndex = -1;
                cmbIdx.SelectedIndex = -1;
                if (cmbDespesa.SelectedIndex == 1)
                {
                    btnPesquisaDesp.Enabled = true;
                    btnPesquisaComp.Enabled = true;
                    btnPesquisaPagto1.Enabled = true;
                }
                else
                {
                    btnPesquisaDesp.Enabled = false;
                    btnPesquisaComp.Enabled = false;
                    btnPesquisaPagto1.Enabled = false;
                }
            }
        }

        private void Iniciar()
        {
            txtDtResgate.MaxLength = 10;
            txtDescricao.MaxLength = 50;
            txtRend.MaxLength = 6;
            txtTaxa.MaxLength = 6;
            txtValor.MaxLength = 10;
        }

        private void ParametrosExcluirConsultar(LancamentoInvestimento lancamentoInvestimento)
        {
            CarregarTela(lancamentoInvestimento);
            txtCatInv.ReadOnly = true;
            txtCodCrt.ReadOnly = true;
            txtCodigo.ReadOnly = true;
            txtCodPrd.ReadOnly = true;
            txtCodObj.ReadOnly = true;
            txtCodTipo.ReadOnly = true;
            txtContador.ReadOnly = true;
            txtCorretora.ReadOnly = true;
            txtData.Enabled = false;
            txtdataalt.Enabled = false;
            txtdatalanc.Enabled = false;
            txtDescricao.ReadOnly = true;
            txtPrdDsc.ReadOnly = true;
            txtDscObj.ReadOnly = true;
            //txtDtRendAtu.Enabled = false;
            txtDtResgate.ReadOnly = true;
            txtIdDesp.ReadOnly = true;
            txtRend.ReadOnly = true;
            txtSeqRecor.ReadOnly = true;
            txtTaxa.ReadOnly = true;
            txtTipInv.ReadOnly = true;
            txtuseralt.ReadOnly = true;
            txtuserlanc.ReadOnly = true;
            txtValor.ReadOnly = true;

            txtCodDesp.ReadOnly = true;
            txtDespesa.ReadOnly = true;
            txtCodComp.ReadOnly = true;
            txtComprador.ReadOnly = true;
            txtCodPagto.ReadOnly = true;
            txtPagto.ReadOnly = true;
            //txtValorAtual.ReadOnly = true;
            txtVenc.Enabled = false;
            //txtVlrBru.ReadOnly = true;
            //txtVlrLiq.ReadOnly = true;
            cmbDespesa.Enabled = false;
            cmbIdx.Enabled = false;
            cmbRecor.Enabled = false;
            cmbRisco.Enabled = false;
            cmbMoeda.Enabled = false;
            btnCrt.Enabled = false;
            btnObj.Enabled = false;
            btnPrdInv.Enabled = false;
            txtCatInv.BackColor = Color.White;
            txtCodCrt.BackColor = Color.White;
            txtCodigo.BackColor = Color.White;
            txtCodPrd.BackColor = Color.White;
            txtCodObj.BackColor = Color.White;
            txtCodTipo.BackColor = Color.White;
            txtContador.BackColor = Color.White;
            txtCorretora.BackColor = Color.White;
            txtData.BackColor = Color.White;
            txtdataalt.BackColor = Color.White;
            txtdatalanc.BackColor = Color.White;
            txtDescricao.BackColor = Color.White;
            txtPrdDsc.BackColor = Color.White;
            txtDscObj.BackColor = Color.White;
            //txtDtRendAtu.BackColor = Color.White;
            txtDtResgate.BackColor = Color.White;
            txtIdDesp.BackColor = Color.White;
            txtRend.BackColor = Color.White;
            txtSeqRecor.BackColor = Color.White;
            txtTaxa.BackColor = Color.White;
            txtTipInv.BackColor = Color.White;
            txtuseralt.BackColor = Color.White;
            txtuserlanc.BackColor = Color.White;
            txtValor.BackColor = Color.White;
            //txtValorAtual.BackColor = Color.White;
            txtVenc.BackColor = Color.White;
            //txtVlrBru.BackColor = Color.White;
            //txtVlrLiq.BackColor = Color.White;
            txtCodDesp.BackColor = Color.White;
            txtDespesa.BackColor = Color.White;
            txtCodComp.BackColor = Color.White;
            txtComprador.BackColor = Color.White;
            txtCodPagto.BackColor = Color.White;
            txtPagto.BackColor = Color.White;

            cmbRisco.BackColor = Color.White;
            cmbIdx.BackColor = Color.White;
            cmbMoeda.BackColor = Color.White;

            if (acaoNaTelaSelecionada == AcaoNaTela.Consultar)
            {
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                lancamentoInvestimento.Contador = Convert.ToInt32(new LancamentoInvestimento_N(conexao).ContRecor(lancamentoInvestimento.InvSeqRec));
                txtContador.Text = lancamentoInvestimento.Contador.ToString();
                if (cmbRecor.SelectedIndex == 1)
                {
                    btnGravar.Visible = false;
                    btnAporte.Visible = true;
                    //btnExcluirTodos.Visible = true;
                    //btnExcluirTodos.Text = "Excluir todas as " + lancamentoInvestimento.Contador + " Recorrências";
                    btnAporte.Focus();
                }
                else if (cmbRecor.SelectedIndex == 0)
                {
                    btnGravar.Visible = false;
                    btnAporte.Visible = true;
                    btnAporte.Focus();
                }
            }

        }

        private void CarregarTela(LancamentoInvestimento lancamentoInvestimento)
        {
            LancamentoInvestimento_N lancamentoInvestimento_N = new LancamentoInvestimento_N(conexao);
            List<LancamentoInvestimento> lancamentoInvestimentosList = new List<LancamentoInvestimento>();
            lancamentoInvestimentosList = lancamentoInvestimento_N.UltimoMvto(lancamentoInvestimento.IdLancInv);
            if (lancamentoInvestimentosList != null)
            {
                foreach (LancamentoInvestimento listaInvestimento in lancamentoInvestimentosList)
                {
                    lancamentoInvestimento.InvVlrAtu = listaInvestimento.InvVlrAtu;
                    lancamentoInvestimento.InvVlrLiq = listaInvestimento.InvVlrLiq;
                    lancamentoInvestimento.InvRendBruAtu = listaInvestimento.InvRendBruAtu;
                    lancamentoInvestimento.InvRendLiqAtu = listaInvestimento.InvRendLiqAtu;
                }
            }

            string valorInvConvertido = lancamentoInvestimento.InvVlrIni.ToString("N2");
            string valorAtuDespConvertido = lancamentoInvestimento.InvVlrAtu.ToString("N2");
            string valorAtuLiqDespConvertido = lancamentoInvestimento.InvVlrLiq.ToString("N2");
            string valorBruConvertido = lancamentoInvestimento.InvRendBruAtu.ToString("N2");
            string valorLiqDespConvertido = lancamentoInvestimento.InvRendLiqAtu.ToString("N2");
            dataHora = DateTime.Now;
            //  if (acaoNaTelaSelecionada != AcaoNaTela.Replicar)
            // {
            txtCodigo.Text = lancamentoInvestimento.IdLancInv.ToString();
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Consultar || acaoNaTelaSelecionada == AcaoNaTela.Replicar)
            {
                txtData.Text = lancamentoInvestimento.InvData.ToString();
                txtVenc.Text = lancamentoInvestimento.InvVenc.ToString();
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                txtData.Text = dataHora.ToShortDateString();
            }

            txtValorcAporte.Text = lancamentoInvestimento.AporteTotal.ToString();
            FormataMoeda formataMoedaVAporte = new FormataMoeda();
            formataMoedaVAporte.TextBoxMoeda(txtValorcAporte);
            txtCodObj.Text = lancamentoInvestimento.CodObjInv.ToString();
            txtDscObj.Text = lancamentoInvestimento.ObjDesc;
            txtCodCrt.Text = lancamentoInvestimento.CodCrt.ToString();
            txtCorretora.Text = lancamentoInvestimento.CrtDesc;
            txtCodPrd.Text = lancamentoInvestimento.CodPrdInv.ToString();
            txtPrdDsc.Text = lancamentoInvestimento.PrdDesc;
            txtCatInv.Text = lancamentoInvestimento.TipCat;
            txtTipInv.Text = lancamentoInvestimento.TipDesc;
            txtCodTipo.Text = lancamentoInvestimento.CodTipo.ToString();
            txtDescricao.Text = lancamentoInvestimento.InvDesc;
            txtRend.Text = lancamentoInvestimento.InvRend.ToString();
            txtTaxa.Text = lancamentoInvestimento.InvTax.ToString();
            txtValor.Text = lancamentoInvestimento.InvVlrIni.ToString();
            txtDtResgate.Text = lancamentoInvestimento.InvDtRes;
            txtValor.Text = valorInvConvertido;
            txtdatalanc.Text = lancamentoInvestimento.DataLanc.ToString();
            txtdataalt.Text = lancamentoInvestimento.DataAlt.ToString();
            txtIdDesp.Text = lancamentoInvestimento.IdDesp.ToString();
            txtCodDesp.Text = lancamentoInvestimento.CodDesp.ToString();
            txtDespesa.Text = lancamentoInvestimento.DescDesp;
            txtCodComp.Text = lancamentoInvestimento.CodComp.ToString();
            txtComprador.Text = lancamentoInvestimento.DescComp;
            txtCodPagto.Text = lancamentoInvestimento.CodTipoPagto.ToString();
            txtPagto.Text = lancamentoInvestimento.DescTipoPagto;

            if (lancamentoInvestimento.InvRecor == false)
            {
                cmbRecor.SelectedIndex = 0;
            }
            else
            {
                cmbRecor.SelectedIndex = 1;
            }

            if (lancamentoInvestimento.GerarDespesa == false)
            {
                cmbDespesa.SelectedIndex = 0;
            }
            else
            {
                cmbDespesa.SelectedIndex = 1;
            }

            if (lancamentoInvestimento.InvRsc != "")
            {
                cmbRisco.Text = lancamentoInvestimento.InvRsc;
            }
            else
            {
                cmbRisco.SelectedIndex = -1;
            }

            if (lancamentoInvestimento.InvIdx != "")
            {
                cmbIdx.Text = lancamentoInvestimento.InvIdx;
            }
            else
            {
                cmbIdx.SelectedIndex = -1;
            }

            if (lancamentoInvestimento.InvMoeda >= 0)
            {
                cmbMoeda.SelectedIndex = lancamentoInvestimento.InvMoeda;
            }
            else
            {
                cmbMoeda.SelectedIndex = -1;
            }

            lblVlrAtu.Text = " " + valorAtuDespConvertido;

            if (lancamentoInvestimento.InvVlrAtu == 0)
            {
                lblVlrAtu.Text = "0,00";
                lblVlrAtu.ForeColor = Color.Black;
            }
            else if (lancamentoInvestimento.InvVlrAtu < lancamentoInvestimento.InvVlrIni)
            {
                lblVlrAtu.ForeColor = Color.Red;
            }
            else if (lancamentoInvestimento.InvVlrAtu == lancamentoInvestimento.InvVlrIni)
            {
                lblVlrAtu.ForeColor = Color.Black;
            }
            else if (lancamentoInvestimento.InvVlrAtu > lancamentoInvestimento.InvVlrIni)
            {
                lblVlrAtu.ForeColor = Color.Green;
            }

            lblVlrAtuLiq.Text = " " + valorAtuLiqDespConvertido;
            if (lancamentoInvestimento.InvVlrLiq == 0)
            {
                lblVlrAtuLiq.Text = "0,00";
                lblVlrAtuLiq.ForeColor = Color.Black;
            }
            else if (lancamentoInvestimento.InvVlrLiq < lancamentoInvestimento.InvVlrIni)
            {
                lblVlrAtuLiq.ForeColor = Color.Red;
            }
            else if (lancamentoInvestimento.InvVlrLiq == lancamentoInvestimento.InvVlrIni)
            {
                lblVlrAtuLiq.ForeColor = Color.Black;
            }
            else if (lancamentoInvestimento.InvVlrLiq > lancamentoInvestimento.InvVlrIni)
            {
                lblVlrAtuLiq.ForeColor = Color.Green;
            }


            lblVlrBru.Text = " " + valorBruConvertido;
            if (lancamentoInvestimento.InvRendBruAtu == 0)
            {
                lblVlrBru.Text = "0,00";
            }
            else if (lancamentoInvestimento.InvRendBruAtu < 0)
            {
                lblVlrBru.ForeColor = Color.Red;
            }
            else if (lancamentoInvestimento.InvRendBruAtu > 0)
            {
                lblVlrBru.ForeColor = Color.Green;
            }

            lblVlrLiq.Text = valorLiqDespConvertido;

            if (lancamentoInvestimento.InvRendLiqAtu < 0)
            {
                lblVlrLiq.ForeColor = Color.Red;
            }
            else if (lancamentoInvestimento.InvRendLiqAtu > 0)
            {
                lblVlrLiq.ForeColor = Color.Green;
            }
            else if (lancamentoInvestimento.InvRendLiqAtu == 0)
            {
                lblVlrLiq.Text = "0,00";
            }

            if (txtDtResgate.Text == "")
            {
                lblStatus.Text = "Vigente";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Resgatado";
                lblStatus.ForeColor = Color.Red;
            }
            if (lancamentoInvestimento.InvVlrIni > 0 && lancamentoInvestimento.InvVlrAtu > 0)
            {
                decimal rendimento;
                rendimento = Math.Round((lancamentoInvestimento.InvRendLiqAtu / lancamentoInvestimento.AporteTotal * 100), 2);
                lblPerf.Text = rendimento.ToString();
                if (rendimento > 0)
                {
                    lblPerf.ForeColor = Color.Green;
                }
                else if (rendimento < 0)
                {
                    lblPerf.ForeColor = Color.Red;
                }
                else if (rendimento == 0)
                {
                    lblPerf.ForeColor = Color.Black;
                    lblPerf.Text = "0,00";
                }
            }
            else
            {
                lblPerf.Text = "0,00";
            }

            movtoInvestimento = lancamentoInvestimento;
        }

        private void PesquisaObjInv()
        {
            frmSelecionarObjInv selecionarObjInv = new frmSelecionarObjInv(AcaoNaTela.Null, conexao);
            selecionarObjInv.btnAlterar.Visible = false;
            selecionarObjInv.btnCosultar.Visible = false;
            selecionarObjInv.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            selecionarObjInv.btnImprimir.Visible = false;
            DialogResult resultado = selecionarObjInv.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                ObjetivoInv objetivoInvSelecionado;
                int id = selecionarObjInv.objetivoInvSelecionado.IdObjInv;
                txtCodObj.Text = id.ToString();
                txtDscObj.Text = selecionarObjInv.objetivoInvSelecionado.ObjDesc;
                objetivoInvSelecionado = selecionarObjInv.objetivoInvSelecionado;
            }
        }

        private void PesquisaPrdInv()
        {
            frmSelecionarProdutoInv selecionarPrdInv = new frmSelecionarProdutoInv(AcaoNaTela.Null, conexao);
            selecionarPrdInv.btnAlterar.Visible = false;
            selecionarPrdInv.btnCosultar.Visible = false;
            selecionarPrdInv.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            selecionarPrdInv.btnImprimir.Visible = false;
            DialogResult resultado = selecionarPrdInv.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                ProdutoInv prdInvSelecionado;
                int id = selecionarPrdInv.investimentoSelecionado.IdPrdInv;
                txtCodPrd.Text = id.ToString();
                txtPrdDsc.Text = selecionarPrdInv.investimentoSelecionado.PrdDsc;
                txtCodTipo.Text = selecionarPrdInv.investimentoSelecionado.PrdTipo.ToString();
                txtTipInv.Text = selecionarPrdInv.investimentoSelecionado.PrdDescTipo;
                txtCatInv.Text = selecionarPrdInv.investimentoSelecionado.CatInv;
                prdInvSelecionado = selecionarPrdInv.investimentoSelecionado;
                txtDescricao.Text = txtPrdDsc.Text;
            }
        }

        private void PesquisaCrtInv()
        {
            frmSelecionarCorretora selecionarCrtInv = new frmSelecionarCorretora(AcaoNaTela.Null, conexao);
            selecionarCrtInv.btnAlterar.Visible = false;
            selecionarCrtInv.btnCosultar.Visible = false;
            selecionarCrtInv.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            selecionarCrtInv.btnImprimir.Visible = false;
            DialogResult resultado = selecionarCrtInv.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                Corretora crtInvSelecionado;
                int id = selecionarCrtInv.CorretoraSelecionado.IdCorretora;
                txtCodCrt.Text = id.ToString();
                txtCorretora.Text = selecionarCrtInv.CorretoraSelecionado.DesCorretora;
                crtInvSelecionado = selecionarCrtInv.CorretoraSelecionado;
            }
        }

        private int SequenceIdLancInv(LancamentoInvestimento lancamentoInvestimento)
        {
            return lancamentoInvestimento.SeqIdInv = new LancamentoInvestimento_N(conexao).NewID();
        }

        private int SequenceIdRec(LancamentoInvestimento lancamentoInvestimento)
        {
            if (cmbRecor.SelectedIndex == 1)
            {
                return lancamentoInvestimento.InvSeqRec = new LancamentoInvestimento_N(conexao).NewIdRecor();
            }
            else
            {
                return lancamentoInvestimento.InvSeqRec = 0;
            }
        }

        private int SequenceIdLanc(LancamentoDespesa lancamentoDespesa)
        {
            return lancamentoDespesa.SeqIdDesp = new LancamentoDespesa_N(conexao).NewID();
        }

        private int SequenceIdMovto(LancamentoInvestimento lancamentoInvestimento)
        {
            return lancamentoInvestimento.IdSeqMov = new LancamentoInvestimento_N(conexao).NewIdMovto();
        }

        private int SequenceIdPagto(LancamentoDespesa lancamentoDespesa)
        {
            return lancamentoDespesa.SeqIdPagto = new PagamentoDespesa_N(conexao).SequenceIdPgto();
        }

        private int SequenceLancPagto(LancamentoDespesa lancamentoDespesa)
        {
            return lancamentoDespesa.SeqLancPagto = new LancamentoDespesa_N(conexao).SequenceLancPagto();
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
                txtCodComp.Text = selecionarDespesa.despesaSelecionada.IdComprador.ToString();
                txtComprador.Text = selecionarDespesa.despesaSelecionada.DescComprador;
                despesaSelecao = selecionarDespesa.despesaSelecionada;
                //txtDescricao.Text = txtDespesa.Text;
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


        private void InsertUpdateInv(LancamentoInvestimento lancamentoInvestimento)
        {
            var data = "1900-01-01";
            DateTime dtresgate = Convert.ToDateTime(data);
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            var lancamentoInvestimento_N = new LancamentoInvestimento_N(cx);
            cx.Conectar();
            cx.IniciarTransacao();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir || acaoNaTelaSelecionada == AcaoNaTela.Replicar)
            {
                if ((int.Parse(txtQtdeRecor.Text) == 0))
                {
                    try
                    {
                        SequenceIdLancInv(lancamentoInvestimento);
                        lancamentoInvestimento.IdLancInv = lancamentoInvestimento.SeqIdInv;
                        lancamentoInvestimento.InvData = Convert.ToDateTime(txtData.Text);
                        lancamentoInvestimento.CodObjInv = Convert.ToInt32(txtCodObj.Text);
                        lancamentoInvestimento.CodCrt = Convert.ToInt32(txtCodCrt.Text);
                        lancamentoInvestimento.InvRecor = Convert.ToBoolean(cmbRecor.SelectedIndex);
                        lancamentoInvestimento.CodPrdInv = Convert.ToInt32(txtCodPrd.Text);
                        lancamentoInvestimento.CodTipo = Convert.ToInt32(txtCodTipo.Text);
                        lancamentoInvestimento.InvDesc = txtDescricao.Text;
                        lancamentoInvestimento.GerarDespesa = Convert.ToBoolean(cmbDespesa.SelectedIndex);
                        lancamentoInvestimento.InvRsc = cmbRisco.Text;
                        lancamentoInvestimento.InvIdx = cmbIdx.Text;
                        lancamentoInvestimento.InvMoeda = cmbMoeda.SelectedIndex;
                        lancamentoInvestimento.InvRend = Convert.ToDecimal(txtRend.Text);
                        lancamentoInvestimento.InvTax = Convert.ToDecimal(txtTaxa.Text);
                        lancamentoInvestimento.InvVlrIni = Convert.ToDecimal(txtValor.Text);
                        lancamentoInvestimento.InvVenc = Convert.ToDateTime(txtVenc.Text);
                        lancamentoInvestimento.InvDtRes = txtDtResgate.Text;

                        //if (cmbDespesa.SelectedIndex == 1)
                        //{
                        //    lancamentoInvestimento.IdDesp = Convert.ToInt32(txtIdDesp.Text);
                        //}


                        if (lancamentoInvestimento.InvRecor == false)
                        {
                            lancamentoInvestimento.InvQtdRec = 0;
                            lancamentoInvestimento.InvNumRec = 0;
                            lancamentoInvestimento.InvSeqRec = 0;
                        }

                        lancamentoInvestimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                        lancamentoInvestimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                        lancamentoInvestimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                        lancamentoInvestimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);


                        if (lancamentoInvestimento.GerarDespesa == false)
                        {
                            lancamentoInvestimento.IdDesp = 0;
                        }
                        else
                        {
                            LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                            var lancamentoDespesa_N = new LancamentoDespesa_N(cx);
                            var pagamentoDepesa_N = new PagamentoDespesa_N(cx);
                            try
                            {
                                SequenceIdLanc(lancamentoDespesa);
                                lancamentoDespesa.IdDesp = lancamentoDespesa.SeqIdDesp;
                                lancamentoDespesa.DataDesp = Convert.ToDateTime(txtData.Text);
                                lancamentoDespesa.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                                lancamentoDespesa.CodCat = Convert.ToInt32(txtCodCat.Text);
                                lancamentoDespesa.DetDesp = txtDescricao.Text;
                                lancamentoDespesa.CodComp = Convert.ToInt32(txtCodComp.Text);
                                lancamentoDespesa.PagRecor = "Não";
                                lancamentoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                                lancamentoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                                lancamentoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                                lancamentoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                                lancamentoDespesa_N.Inserir(lancamentoDespesa);

                                SequenceIdPagto(lancamentoDespesa);
                                SequenceLancPagto(lancamentoDespesa);
                                lancamentoDespesa.IdPagto = lancamentoDespesa.SeqIdPagto;
                                lancamentoDespesa.DataVenc = Convert.ToDateTime(txtData.Text);
                                lancamentoDespesa.DataPagto = (Convert.ToDateTime(txtData.Text));
                                lancamentoDespesa.CodPagto1 = Convert.ToInt32(txtCodPagto.Text);
                                lancamentoDespesa.CodPagto2 = 0;
                                lancamentoDespesa.CodPagto3 = 0;
                                lancamentoDespesa.ValDesp = Convert.ToDouble(txtValor.Text);
                                lancamentoDespesa.ValDesc = 0.00;
                                lancamentoDespesa.ValJuros = 0.00;
                                lancamentoDespesa.ValPagto1 = lancamentoDespesa.ValDesp;
                                lancamentoDespesa.ValPagto2 = 0.00;
                                lancamentoDespesa.ValPagto3 = 0.00;
                                lancamentoDespesa.ValTotal = lancamentoDespesa.ValDesp;
                                lancamentoDespesa.PagRel = "Sim";
                                lancamentoDespesa.PagParc = "Mês";
                                lancamentoDespesa.IdDespPagto = lancamentoDespesa.SeqIdDesp;
                                //mes
                                //lancamentoDespesa.IdDespPagto = lancamentoDespesa.SeqIdDesp;
                                //int validaMetaCat = lancamentoDespesa_N.ValidaMetaCat(Convert.ToInt32(lancamentoDespesa.CodCat));
                                //if (validaMetaCat > 0)
                                //{
                                //    lancamentoDespesa.IdMetaCat = validaMetaCat;
                                //}

                                pagamentoDepesa_N.Inserir(lancamentoDespesa);
                                lancamentoInvestimento.IdDesp = lancamentoDespesa.IdDesp;

                            }
                            catch (Exception ex)
                            {
                                MFMessageBox.Show("Não foi possível inserir o Lançamento da Despesa. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                cx.CancelarTransacao();
                                cx.Desconectar();
                            }
                        }
                        lancamentoInvestimento_N.Inserir(lancamentoInvestimento);

                        //Inclusão na tabela de aporte
                        frmLancamentoInvAporte fAporte = new frmLancamentoInvAporte(lancamentoInvestimento, cx, 1);
                        lancamentoInvestimento.IdAporte = fAporte.SequenceIdApt(lancamentoInvestimento);
                        lancamentoInvestimento.IdLancInv = lancamentoInvestimento.SeqIdInv;
                        lancamentoInvestimento.DataAporte = lancamentoInvestimento.InvData;
                        lancamentoInvestimento.ValorAporte = lancamentoInvestimento.InvVlrIni;
                        lancamentoInvestimento.LancAporteIni = true;
                        lancamentoInvestimento.CodUserLancApt = lancamentoInvestimento.CodUserLanc;
                        lancamentoInvestimento.DtLancApt = lancamentoInvestimento.DataLanc;
                        lancamentoInvestimento.CodUserAltApt = lancamentoInvestimento.CodUserAlt;
                        lancamentoInvestimento.DtAltApt = lancamentoInvestimento.DataAlt;


                        if (lancamentoInvestimento.IdAporte > 0)
                        {
                            lancamentoInvestimento_N.InserirAporte(lancamentoInvestimento);
                        }
                        else
                        {
                            MFMessageBox.Show("Não foi possível inserir o Lançamento de Aporte de Investimento. ", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.DialogResult = DialogResult.No;
                            cx.CancelarTransacao();
                            cx.Desconectar();
                            return;
                        }

                        //Inclusão na tabela de Movimento
                        frmMovInvestimento fMovto = new frmMovInvestimento(lancamentoInvestimento, cx, 1);
                        lancamentoInvestimento.InvIdMovto = fMovto.SequenceIdMovto(lancamentoInvestimento);
                        lancamentoInvestimento.LancMovtoIni = true;
                        lancamentoInvestimento.CodUserLancMov = Convert.ToInt32(txtuserlanc.Text);
                        lancamentoInvestimento.DataLancMov = DateTime.Now;
                        lancamentoInvestimento.DataAltMov = lancamentoInvestimento.DataLancMov;
                        lancamentoInvestimento.IdLancInv = lancamentoInvestimento.IdLancInv;
                        lancamentoInvestimento.InvDtRendAtu = lancamentoInvestimento.InvData;
                        lancamentoInvestimento.InvVlrAtu = lancamentoInvestimento.InvVlrIni;
                        lancamentoInvestimento.InvVlrLiq = lancamentoInvestimento.InvVlrIni;
                        lancamentoInvestimento.InvRendBruAtu = 0;
                        lancamentoInvestimento.InvRendLiqAtu = 0;
                        lancamentoInvestimento.CodUserAltMov = Convert.ToInt32(txtuseralt.Text);

                        if (lancamentoInvestimento.InvIdMovto > 0)
                        {
                            lancamentoInvestimento_N.InserirMovto(lancamentoInvestimento, 1);
                        }
                        else
                        {
                            MFMessageBox.Show("Não foi possível inserir o Lançamento de Movimento do Investimento. ", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.DialogResult = DialogResult.No;
                            cx.CancelarTransacao();
                            cx.Desconectar();
                            return;
                        }

                        MFMessageBox.Show("Registro inserido com sucesso. Código: " + lancamentoInvestimento.SeqIdInv);

                        cx.TerminarTransacao();
                        this.DialogResult = DialogResult.Yes;
                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível inserir o Lançamento de Investimento. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                        cx.CancelarTransacao();
                        cx.Desconectar();
                    }
                }
                #region Inserir Recorrência
                //else
                //{
                //    SequenceIdRec(lancamentoInvestimento);
                //    //SequenceParc(lancamentoDespesa);

                //    for (int i = 0; i < datagridRecorrencia.RowCount; i++)
                //    {
                //        SequenceIdLanc(lancamentoInvestimento);
                //        lancamentoInvestimento.IdDesp = lancamentoInvestimento.SeqIdDesp;
                //        lancamentoInvestimento.DataDesp = Convert.ToDateTime(txtData.Text);
                //        lancamentoInvestimento.CodDesp = Convert.ToInt32(txtCodDesp.Text);
                //        lancamentoInvestimento.CodCat = Convert.ToInt32(txtCodCat.Text);
                //        lancamentoInvestimento.CodComp = Convert.ToInt32(txtCodComp.Text);
                //        lancamentoInvestimento.ValDesp = Convert.ToDouble(datagridRecorrencia.Rows[i].Cells[4].Value);
                //        lancamentoInvestimento.DataVenc = Convert.ToDateTime(datagridRecorrencia.Rows[i].Cells[3].Value);
                //        lancamentoInvestimento.PagRecor = cmbRecorrencia.Text;
                //        lancamentoInvestimento.PagParc = cmbTipoRecor.Text;
                //        if (cmbRecorrencia.SelectedIndex == 0)
                //        {
                //            lancamentoInvestimento.QtdRecor = 0;
                //            lancamentoInvestimento.NumRecor = 0;
                //        }

                //        else if (cmbRecorrencia.SelectedIndex == 1)
                //        {
                //            lancamentoInvestimento.QtdRecor = Convert.ToInt32(txtQtdeRecor.Text);
                //            lancamentoInvestimento.AnoRecor = Convert.ToInt32(txtAnoRecor.Text);
                //            lancamentoInvestimento.NumRecor = Convert.ToInt32(datagridRecorrencia.Rows[i].Cells[1].Value);
                //            if (txtInicioRecor.Text == (0).ToString())
                //            {
                //                if (txtAnoRecor.Text == (0).ToString())
                //                {
                //                    lancamentoInvestimento.DetDesp = txtDescricao.Text + " " + lancamentoInvestimento.NumRecor + "/" + lancamentoInvestimento.QtdRecor;
                //                }
                //                else
                //                {
                //                    lancamentoInvestimento.DetDesp = txtDescricao.Text + " " + lancamentoInvestimento.NumRecor + "/" + lancamentoInvestimento.AnoRecor;
                //                }
                //            }

                //            else
                //            {
                //                if (txtAnoRecor.Text == (0).ToString())
                //                {
                //                    lancamentoInvestimento.DetDesp = txtDescricao.Text + " " + lancamentoInvestimento.NumRecor + "/" + txtFimRecor.Text;
                //                }
                //                else
                //                {
                //                    lancamentoInvestimento.DetDesp = txtDescricao.Text + " " + lancamentoInvestimento.NumRecor + "/" + lancamentoInvestimento.AnoRecor;
                //                }
                //            }
                //        }
                //        #region gravar parcelado
                //        //if (cmbTipoRecor.SelectedIndex == 0)
                //        //{
                //        //    lancamentoDespesa.SeqParc = 0;
                //        //    lancamentoDespesa.QtdParc = 0;
                //        //    lancamentoDespesa.NumParc = 0;
                //        //}

                //        //else if (cmbTipoRecor.SelectedIndex == 1)
                //        //{
                //        //    lancamentoDespesa.QtdParc = Convert.ToInt32(txtQtdeRecor.Text);
                //        //    lancamentoDespesa.NumParc = Convert.ToInt32(datagridRecorrencia.Rows[i].Cells[2].Value);
                //        //    lancamentoDespesa.AnoRecor = Convert.ToInt32(txtAnoRecor.Text);
                //        //    if (txtInicioRecor.Text == (0).ToString())
                //        //    {
                //        //        if (txtAnoRecor.Text == (0).ToString())
                //        //        {
                //        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.QtdRecor;
                //        //        }
                //        //        else
                //        //        {
                //        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                //        //        }
                //        //    }

                //        //    else
                //        //    {
                //        //        if (txtAnoRecor.Text == (0).ToString())
                //        //        {
                //        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + txtFimRecor.Text;
                //        //        }
                //        //        else
                //        //        {
                //        //            lancamentoDespesa.DetDesp = txtDescricao.Text + " " + lancamentoDespesa.NumRecor + "/" + lancamentoDespesa.AnoRecor;
                //        //        }
                //        //    }

                //        //    lancamentoDespesa.DataPagto = lancamentoDespesa.DataVenc;
                //        //    lancamentoDespesa.ValPagto1 = lancamentoDespesa.ValDesp.ToString();
                //        //}
                //        #endregion

                //        lancamentoInvestimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                //        lancamentoInvestimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                //        lancamentoInvestimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                //        lancamentoInvestimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                //        lancamentoInvestimento.IdDespPagto = lancamentoInvestimento.SeqIdDesp;
                //        try
                //        {
                //            lancamentoInvestimento_N.Inserir(lancamentoInvestimento);
                //            InsertUpdatePagto(lancamentoInvestimento);
                //            pagamentoDepesa_N.Inserir(lancamentoInvestimento);
                //        }
                //        catch (Exception ex)
                //        {
                //            MFMessageBox.Show("Não foi possível inserir o Lançamento da Despesa. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //            this.DialogResult = DialogResult.No;
                //            cx.CancelarTransacao();
                //            cx.Desconectar();
                //        }
                //    }
                //    this.DialogResult = DialogResult.Yes;
                //    MFMessageBox.Show("Registros inseridos com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    cx.TerminarTransacao();
                //    cx.Desconectar();

                #endregion
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                lancamentoInvestimento.IdLancInv = Convert.ToInt32(txtCodigo.Text);
                lancamentoInvestimento.InvData = Convert.ToDateTime(txtData.Text);
                lancamentoInvestimento.CodObjInv = Convert.ToInt32(txtCodObj.Text);
                lancamentoInvestimento.CodCrt = Convert.ToInt32(txtCodCrt.Text);
                //.InvRecor = Convert.ToBoolean(cmbRecor.SelectedIndex);
                lancamentoInvestimento.CodPrdInv = Convert.ToInt32(txtCodPrd.Text);
                lancamentoInvestimento.InvDesc = txtDescricao.Text;
                //lancamentoInvestimento.GerarDespesa = Convert.ToBoolean(cmbDespesa.SelectedIndex);
                lancamentoInvestimento.CodTipo = Convert.ToInt32(txtCodTipo.Text);
                lancamentoInvestimento.InvRsc = cmbRisco.Text;
                lancamentoInvestimento.InvIdx = cmbIdx.Text;
                lancamentoInvestimento.InvMoeda = cmbMoeda.SelectedIndex;
                lancamentoInvestimento.InvRend = Convert.ToDecimal(txtRend.Text);
                lancamentoInvestimento.InvTax = Convert.ToDecimal(txtTaxa.Text);
                lancamentoInvestimento.InvVlrIni = Convert.ToDecimal(txtValor.Text);
                lancamentoInvestimento.InvVenc = Convert.ToDateTime(txtVenc.Text);
                lancamentoInvestimento.InvDtRes = txtDtResgate.Text;
                lancamentoInvestimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                lancamentoInvestimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);

                if (cmbDespesa.SelectedIndex == 1)
                {
                    lancamentoInvestimento.IdDesp = Convert.ToInt32(txtIdDesp.Text);
                }

                DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        lancamentoInvestimento_N.Alterar(lancamentoInvestimento);

                        //Alteração na tabela de aporte
                        frmLancamentoInvAporte fAporte = new frmLancamentoInvAporte(lancamentoInvestimento, cx, 1);
                        lancamentoInvestimento.IdAporte = lancamentoInvestimento_N.BuscaAporteIni(lancamentoInvestimento.IdLancInv);
                        lancamentoInvestimento.DataAporte = lancamentoInvestimento.InvData;
                        lancamentoInvestimento.ValorAporte = lancamentoInvestimento.InvVlrIni;
                        lancamentoInvestimento.CodUserAltApt = lancamentoInvestimento.CodUserAlt;
                        lancamentoInvestimento.DtAltApt = lancamentoInvestimento.DataAlt;
                        lancamentoInvestimento_N.AlterarAporte(lancamentoInvestimento);

                        //Alteração na tabela de movimentos
                        lancamentoInvestimento.InvIdMovto = lancamentoInvestimento_N.BuscaMovtoIni(lancamentoInvestimento.IdLancInv);
                        lancamentoInvestimento.IdLancInv = lancamentoInvestimento.IdLancInv;
                        lancamentoInvestimento.InvDtRendAtu = lancamentoInvestimento.InvData;
                        lancamentoInvestimento.InvVlrAtu = lancamentoInvestimento.InvVlrIni;
                        lancamentoInvestimento.InvVlrLiq = lancamentoInvestimento.InvVlrIni;
                        lancamentoInvestimento.InvRendBruAtu = 0;
                        lancamentoInvestimento.InvRendLiqAtu = 0;
                        lancamentoInvestimento.CodUserAltMov = lancamentoInvestimento.CodUserAlt;
                        lancamentoInvestimento.DataAltMov = DateTime.Now;
                        lancamentoInvestimento_N.AlterarMovto(lancamentoInvestimento, 1);


                        cx.TerminarTransacao();
                        MFMessageBox.Show("Registro alterado com sucesso. ", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível alterar o Lançamento da Investimento. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                        cx.CancelarTransacao();
                    }

                    finally
                    {
                        cx.Desconectar();
                    }
                }
            }
        }

        private bool ValidaCampos()
        {
            if (txtValor.Text == "0,00")
            {
                MFMessageBox.Show("O campo Valor Investido é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtValor.Focus();
                return false;
            }
            if (txtCodObj.Text == "")
            {
                MFMessageBox.Show("O campo Objetivo é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnObj.Focus();
                return false;
            }

            if (txtCorretora.Text == "")
            {
                MFMessageBox.Show("O campo Corretora é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnCrt.Focus();
                return false;
            }

            if (cmbRecor.SelectedIndex == -1)
            {
                MFMessageBox.Show("O campo Recorrente é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbRecor.Focus();
                return false;
            }

            if (txtCodPrd.Text == "")
            {
                MFMessageBox.Show("O campo Produto Investimento é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPrdInv.Focus();
                return false;
            }

            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("O campo Descrição é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnCrt.Focus();
                return false;
            }

            if (cmbDespesa.SelectedIndex == -1)
            {
                MFMessageBox.Show("O campo Despesa é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbDespesa.Focus();
                return false;
            }

            if (cmbRisco.SelectedIndex == -1)
            {
                MFMessageBox.Show("O campo Risco é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbRisco.Focus();
                return false;
            }

            if (cmbIdx.SelectedIndex == -1)
            {
                MFMessageBox.Show("O campo Indexador é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbIdx.Focus();
                return false;
            }

            if (txtRend.Text == "0,00" && cmbIdx.SelectedIndex != 3)
            {
                MFMessageBox.Show("O campo % Rendimento é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRend.Focus();
                return false;
            }

            if (txtTaxa.Text == "")
            {
                MFMessageBox.Show("O campo % Taxa é Obrigatório!", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTaxa.Focus();
                return false;
            }
            if (cmbDespesa.SelectedIndex == 1)
            {
                if (txtCodPagto.Text == "")
                {
                    MFMessageBox.Show("O campo Código de Pagamento é obrigatório", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCodPagto.Focus();
                    return false;
                }

                if (txtCodDesp.Text == "")
                {
                    MFMessageBox.Show("O campo Código de Despesa é obrigatório", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCodDesp.Focus();
                    return false;
                }


                if (txtCodComp.Text == "")
                {
                    MFMessageBox.Show("O campo Código de Comprador é obrigatório", "Validação de Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCodComp.Focus();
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
                return;
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir || acaoNaTelaSelecionada == AcaoNaTela.Replicar)
            {
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                LancamentoInvestimento lancamentoInvestimento = new LancamentoInvestimento();
                InsertUpdateInv(lancamentoInvestimento);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                LancamentoInvestimento lancamentoInvestimento = new LancamentoInvestimento();
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InsertUpdateInv(lancamentoInvestimento);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                LancamentoInvestimento lancamentoInvestimento = new LancamentoInvestimento();
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InsertUpdateInv(lancamentoInvestimento);
            }
        }

        //public void Excluir()
        //{
        //    int codigo = Convert.ToInt32(txtCodigo.Text);
        //    ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
        //    cx.Conectar();
        //    cx.IniciarTransacao();
        //    LancamentoInvestimento lancamentoInvestimento = new LancamentoInvestimento();
        //    LancamentoInvestimento_N lancamentoInvestimento_N = new LancamentoInvestimento_N(cx);
        //    lancamentoInvestimento.IdLancInv = Convert.ToInt32(txtCodigo.Text);
        //    DialogResult = MFMessageBox.Show("Deseja Excluir o Registros ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //    if (DialogResult == System.Windows.Forms.DialogResult.Yes)
        //    {
        //        try
        //        {
        //            lancamentoInvestimento_N.ExcluirAporte(codigo,1);
        //        }
        //        catch (Exception ex)
        //        {
        //            MFMessageBox.Show("Não foi possível Excluir Aporte Investimento. Detalhes: " + lancamentoInvestimento.IdLancInv + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        try
        //        {

        //            lancamentoInvestimento_N.ExcluirMovto(codigo,1);
        //        }
        //        catch (Exception ex)
        //        {
        //            MFMessageBox.Show("Não foi possível Excluir Movimento Investimento. Detalhes: " + lancamentoInvestimento.IdLancInv + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        try
        //        {
        //            lancamentoInvestimento_N.Excluir(codigo);
        //            MFMessageBox.Show("Resgistro " + lancamentoInvestimento.IdLancInv + " excluído! ", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            cx.TerminarTransacao();
        //        }
        //        catch (Exception ex)
        //        {
        //            MFMessageBox.Show("Não foi possível Excluir o Lançamento de Investimento. Detalhes: " + "Código: " + lancamentoInvestimento.IdLancInv + "  " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            cx.CancelarTransacao();
        //            return;
        //        }
        //    }
        //}

        //public void ExcluirTodos()
        //{

        //    ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
        //    cx.Conectar();
        //    cx.IniciarTransacao();
        //    int codigo = Convert.ToInt32(txtCodigo.Text);
        //    int pagto = Convert.ToInt32(txtIdPagto.Text);
        //    int seqLancPagto = Convert.ToInt32(txtSeqLancPagto.Text);
        //    LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
        //    LancamentoDespesa_N lancamentoDespesa_N = new LancamentoDespesa_N(cx);
        //    PagamentoDespesa_N pagamentoDespesa_N = new PagamentoDespesa_N(cx);
        //    lancamentoDespesa.IdDesp = Convert.ToInt32(txtCodigo.Text);
        //    lancamentoDespesa.IdPagto = Convert.ToInt32(txtIdPagto.Text);
        //    DialogResult = MFMessageBox.Show("Deseja Excluir os Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        //    if (DialogResult == System.Windows.Forms.DialogResult.Yes)
        //    {
        //        try
        //        {
        //            pagamentoDespesa_N.ExcluirTodosPagto(seqLancPagto);
        //        }
        //        catch (Exception ex)
        //        {
        //            MFMessageBox.Show("Não foi possível Excluir Pagamento Despesa. Detalhes: " + lancamentoDespesa.IdDesp + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        try
        //        {
        //            lancamentoDespesa_N.ExcluirTodos(seqLancPagto);
        //            MFMessageBox.Show("Resgistros excluídos com sucesso! ", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }


        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValor);
        }


        private void txtRend_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBocPercentual(txtRend);
        }

        private void txtTaxa_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBocPercentual(txtTaxa);
        }

        private void txtValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtDtResgate_Leave(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(txtDtResgate.Text))
            {
                if (IsDate(txtDtResgate.Text) == false)
                {
                    MFMessageBox.Show("Data Inválida, informe uma data Válida! ", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtDtResgate.Focus();
                }
            }
        }

        private void txtDtResgate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsNumber(e.KeyChar) == true)
            {
                switch (txtDtResgate.TextLength)
                {
                    case 0:
                        txtDtResgate.Text = "";
                        break;
                    case 2:
                        txtDtResgate.Text = txtDtResgate.Text + "/";
                        txtDtResgate.SelectionStart = 4;
                        break;
                    case 5:
                        txtDtResgate.Text = txtDtResgate.Text + "/";
                        txtDtResgate.SelectionStart = 9;
                        break;
                }
            }
            if (Char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnObj_Click(object sender, EventArgs e)
        {
            PesquisaObjInv();
        }

        private void btnPrdInv_Click(object sender, EventArgs e)
        {
            PesquisaPrdInv();
        }

        private void btnCrt_Click(object sender, EventArgs e)
        {
            PesquisaCrtInv();
        }

        private void cmbMoeda_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbMoeda.SelectedIndex == 0)
            {
                txtSifraoVlrini.Text = "R$";
                txtSifraocAporte.Text = "R$";
            }
            else
            {
                cmbMoeda.SelectedIndex = 1;
                txtSifraoVlrini.Text = "US$";
                txtSifraocAporte.Text = "US$";
            }
        }

        private void btnMovInv_Click(object sender, EventArgs e)
        {
            frmMovInvestimento movInvestimento = new frmMovInvestimento(movtoInvestimento, conexao, 0);
            movInvestimento.ShowDialog();
            movInvestimento.Dispose();
            CarregarTela(movtoInvestimento);
        }

        private void btnAporte_Click(object sender, EventArgs e)
        {
            frmLancamentoInvAporte lancamentoInvAporte = new frmLancamentoInvAporte(movtoInvestimento, conexao, 0);
            lancamentoInvAporte.ShowDialog();
            CarregarTela(movtoInvestimento);
#pragma warning disable CS1690 // Acessar um membro em um campo de uma classe de marshaling por referência pode gerar uma exceção de tempo de execução
            txtValorcAporte.Text = lancamentoInvAporte.totalContas.ToString();
#pragma warning restore CS1690 // Acessar um membro em um campo de uma classe de marshaling por referência pode gerar uma exceção de tempo de execução
            FormataTextMoney.ToMoney(txtValorcAporte, "N2");
            lancamentoInvAporte.Dispose();
        }

        private void btnPesquisaDesp_Click(object sender, EventArgs e)
        {
            PesquisaDespesa();
        }

        private void btnPesquisaPagto1_Click(object sender, EventArgs e)
        {
            PesquisaFormaPagto(txtPagto, txtCodPagto);
        }

        private void btnPesquisaComp_Click(object sender, EventArgs e)
        {
            PesquisaComprador();
        }

        private void cmbDespesa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDespesa.SelectedIndex == 1)
            {
                btnPesquisaDesp.Enabled = true;
                btnPesquisaComp.Enabled = true;
                btnPesquisaPagto1.Enabled = true;
            }
            else
            {
                btnPesquisaDesp.Enabled = false;
                btnPesquisaComp.Enabled = false;
                btnPesquisaPagto1.Enabled = false;
            }
        }

        private void btnRetParc_Click(object sender, EventArgs e)
        {
            frmLancamentoRetiradaParcial lancamentoInvAporte = new frmLancamentoRetiradaParcial(movtoInvestimento, conexao, 0);
            lancamentoInvAporte.ShowDialog();
            CarregarTela(movtoInvestimento);
            txtValorcAporte.Text = lancamentoInvAporte.totalContas.ToString();
            FormataTextMoney.ToMoney(txtValorcAporte, "N2");
            lancamentoInvAporte.Dispose();
        }
    }
}

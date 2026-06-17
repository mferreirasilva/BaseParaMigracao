using C_Acesso_a_Dados;
using C_Modelo;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmLancamentoRendimento : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        private ConexaoDados conexao;

        public frmLancamentoRendimento(AcaoNaTela acaoNaTela, CarregaDataGridRendimento_M carregaDataGridRendimento, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            txtDescricao.MaxLength = 50;
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Lancamento Rendimento";
                ActiveControl = txtData;
                Iniciar();
                //cmbBenef.SelectedIndex = -1;
                //cmbOrigem.SelectedIndex = -1;
                cmbPagto1.SelectedIndex = -1;
                cmbPagto2.SelectedIndex = -1;
                cmbPagto3.SelectedIndex = -1;
                txtValPagto1.ReadOnly = true;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Lancamento Rendimento";
                CarregarTela(carregaDataGridRendimento);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Excluir)
            {
                this.Text = "Excluir Lancamento Rendimento";
                ParametrosExcluirConsultar(carregaDataGridRendimento);
                ActiveControl = btnExcluir;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Lancamento Rendimento";
                ParametrosExcluirConsultar(carregaDataGridRendimento);
                ActiveControl = btnCancelar;
            }
        }

        private void Iniciar()
        {
            txtDescricao.MaxLength = 50;
            //CarregaComboBenef();
            //CarregaComboOrigem();
            CarregaComboFormaPagto1();
            CarregaComboFormaPagto2();
            CarregaComboFormaPagto3();    
        }

        private void ParametrosExcluirConsultar(CarregaDataGridRendimento_M carregaDataGridRendimento)
        {
            CarregarTela(carregaDataGridRendimento);
            txtCodigo.ReadOnly = true;
            txtData.Enabled = false;
            txtDescricao.ReadOnly = true;
            txtCodBenef.ReadOnly = true;
            txtBeneficiario.ReadOnly = true;
            txtCodOri.ReadOnly = true;
            txtOrigem.ReadOnly = true;
            //cmbBenef.Enabled = false;
            //cmbOrigem.Enabled = false;
            txtValor.ReadOnly = true;
            txtValPagto1.ReadOnly = true;
            txtValPagto2.ReadOnly = true;
            txtValPagto3.ReadOnly = true;
            cmbPagto1.Enabled = false;
            cmbPagto2.Enabled = false;
            cmbPagto3.Enabled = false;
            txtSomaPagto.ReadOnly = true;
            txtDescricao.TabStop = false;
            btnAddDesp1.Enabled = false;
            btnAddDesp2.Enabled = false;
            btnDelDesp1.Enabled = false;
            btnDelDesp2.Enabled = false;
            btnDelDesp3.Enabled = false;
            btnPesquisaBenef.Enabled = false;
            btnPesquisaOri.Enabled = false;
            txtSomaPagto.BackColor = Color.White;
            txtValor.BackColor = Color.White;
            txtValPagto1.BackColor = Color.White;
            txtValPagto2.BackColor = Color.White;
            txtValPagto3.BackColor = Color.White;
            txtCodigo.BackColor = Color.White;
            //cmbBenef.BackColor = Color.White;
            //cmbOrigem.BackColor = Color.White;
            cmbPagto1.BackColor = Color.White;
            cmbPagto2.BackColor = Color.White;
            cmbPagto3.BackColor = Color.White;

            if (acaoNaTelaSelecionada == AcaoNaTela.Consultar)
            {
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                btnGravar.Visible = false;
                btnExcluir.Visible = true;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(CarregaDataGridRendimento_M carregaDataGridRendimento)
        {
            txtDescricao.MaxLength = 50;
            //CarregaComboBenef();
            //CarregaComboOrigem();
            CarregaComboFormaPagto1();
            CarregaComboFormaPagto2();
            CarregaComboFormaPagto3();
            cmbBenef.SelectedIndex = -1;
            cmbOrigem.SelectedIndex = -1;
            txtCodigo.Text = carregaDataGridRendimento.IdRend.ToString();
            txtData.Text = carregaDataGridRendimento.DataReceb.ToString();
            txtDescricao.Text = carregaDataGridRendimento.RendDesc;
            txtCodBenef.Text = carregaDataGridRendimento.CodBenef.ToString();
            txtBeneficiario.Text = carregaDataGridRendimento.Benef;
            txtCodOri.Text = carregaDataGridRendimento.CodOri.ToString();
            txtOrigem.Text = carregaDataGridRendimento.Origem;
            //cmbBenef.Text = carregaDataGridRendimento.Benef;
            //cmbOrigem.Text = carregaDataGridRendimento.Origem;
            txtValor.Text = carregaDataGridRendimento.ValorTotal;
            txtIdPagto.Text = carregaDataGridRendimento.IdReceb.ToString();
            if (carregaDataGridRendimento.CodPagto1 > 0)
            {
                lblFormaPagto1.Visible = true;
                cmbPagto1.Visible = true;
                txtSifrao1.Visible = true;
                txtValPagto1.Visible = true;
                btnAddDesp1.Visible = true;
                btnDelDesp1.Visible = true;
                cmbPagto1.Text = carregaDataGridRendimento.NomePagto1;
                txtValPagto1.Text = carregaDataGridRendimento.ValPagto1;
            }
            else
            {
                lblFormaPagto1.Visible = false;
                cmbPagto1.Visible = false;
                txtSifrao1.Visible = false;
                txtValPagto1.Visible = false;
                btnAddDesp1.Visible = false;
                btnDelDesp1.Visible = false;
                cmbPagto1.SelectedIndex = -1;
                txtValPagto1.Text = "0,00";
            }
            if (carregaDataGridRendimento.CodPagto2 > 0)
            {
                lblFormaPagto2.Visible = true;
                cmbPagto2.Visible = true;
                txtSifrao2.Visible = true;
                txtValPagto2.Visible = true;
                btnAddDesp2.Visible = true;
                btnDelDesp2.Visible = true;
                cmbPagto2.Text = carregaDataGridRendimento.NomePagto2;
                txtValPagto2.Text = carregaDataGridRendimento.ValPagto2;
            }
            else
            {
                lblFormaPagto2.Visible = false;
                cmbPagto2.Visible = false;
                txtSifrao2.Visible = false;
                txtValPagto2.Visible = false;
                btnAddDesp2.Visible = false;
                btnDelDesp2.Visible = false;
                cmbPagto2.SelectedIndex = -1;
                txtValPagto2.Text = "0,00";
            }

            if (carregaDataGridRendimento.CodPagto3 > 0)
            {
                lblFormaPagto3.Visible = true;
                cmbPagto3.Visible = true;
                txtSifrao3.Visible = true;
                txtValPagto3.Visible = true;
                btnDelDesp3.Visible = true;
                cmbPagto3.Text = carregaDataGridRendimento.NomePagto3;
                txtValPagto3.Text = carregaDataGridRendimento.ValPagto3;
            }
            else
            {
                lblFormaPagto3.Visible = false;
                cmbPagto3.Visible = false;
                txtSifrao3.Visible = false;
                txtValPagto3.Visible = false;
                btnDelDesp3.Visible = false;
                cmbPagto3.SelectedIndex = -1;
                txtValPagto3.Text = "0,00";
            }
            if (carregaDataGridRendimento.CodPagto1 > 0 || carregaDataGridRendimento.CodPagto2 > 0 || carregaDataGridRendimento.CodPagto3 > 0)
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

            txtuserlanc.Text = carregaDataGridRendimento.CodUserLanc.ToString();
            txtdatalanc.Text = carregaDataGridRendimento.DataLanc.ToString();
            txtuseralt.Text = carregaDataGridRendimento.CodUserAlt.ToString();
            txtdataalt.Text = carregaDataGridRendimento.DataAlt.ToString();
        }

        private void PesquisaBeneficiario()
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
                txtCodBenef.Text = id.ToString();
                txtBeneficiario.Text = selecionarComprador.compradorSelecionado.NomComp;
                compradorSelecao = selecionarComprador.compradorSelecionado;
            }
        }


        private void PesquisaOrigem()
        {
            frmSelecionarOrigemRendimento selecionarOrigem = new frmSelecionarOrigemRendimento(conexao);
            selecionarOrigem.btnAlterar.Visible = false;
            selecionarOrigem.btnCosultar.Visible = false;
            selecionarOrigem.btnExcluir.Visible = false;
            //selecionarComprador.btnnovo.Visible = false;
            selecionarOrigem.btnImprimir.Visible = false;
            DialogResult resultado = selecionarOrigem.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                OrigemRendimento origemSelecao;
                int id = selecionarOrigem.origemRendimentoSelecionada.IdOri;
                int? idBenef = selecionarOrigem.origemRendimentoSelecionada.CodBenefPref;
                txtCodOri.Text = id.ToString();
                txtOrigem.Text = selecionarOrigem.origemRendimentoSelecionada.OriRend;
                txtTipoOri.Text = "Teste";
                txtCodBenef.Text = idBenef.ToString();
                txtBeneficiario.Text = selecionarOrigem.origemRendimentoSelecionada.NomBenef;

                origemSelecao = selecionarOrigem.origemRendimentoSelecionada;
            }
        }

        /*
        private void CarregaComboBenef()
        {
            var dt = new LancamentoRendimento_N(conexao).CarregaBeneficiario();
            cmbBenef.DataSource = dt;
            cmbBenef.DisplayMember = "Nom_Comp";
            cmbBenef.ValueMember = "Cod_Comp";           
        }
       
        private void CarregaComboOrigem()
        {
            var dt = new LancamentoRendimento_N(conexao).CarregaOrigemRecebimento();
            cmbOrigem.DataSource = dt;
            cmbOrigem.DisplayMember = "Ori_Rend";
            cmbOrigem.ValueMember = "Cod_Ori";
        }
        */

        private void CarregaComboFormaPagto1()
        {
            var dt = new LancamentoRendimento_N(conexao).CarregaFormaPagamento();
            cmbPagto1.DataSource = dt;
            cmbPagto1.DisplayMember = "Nom_Pagto";
            cmbPagto1.ValueMember = "Cod_Pagto";
        }

        private void CarregaComboFormaPagto2()
        {
            var lancamentoRendimento_N = new LancamentoRendimento_N(conexao);
            var dt = new LancamentoRendimento_N(conexao).CarregaFormaPagamento();
            cmbPagto2.DataSource = dt;
            cmbPagto2.DisplayMember = "Nom_Pagto";
            cmbPagto2.ValueMember = "Cod_Pagto";
        }

        private void CarregaComboFormaPagto3()
        {
            var lancamentoRendimento_N = new LancamentoRendimento_N(conexao);
            var dt = new LancamentoRendimento_N(conexao).CarregaFormaPagamento();
            cmbPagto3.DataSource = dt;
            cmbPagto3.DisplayMember = "Nom_Pagto";
            cmbPagto3.ValueMember = "Cod_Pagto";
        }

        //private void PesquisaFormaPagto(TextBox txt, TextBox cod)
        //{
        //    frmSelecionarFormaPagto selecionarPagto = new frmSelecionarFormaPagto();
        //    selecionarPagto.btnAlterar.Visible = false;
        //    selecionarPagto.btnCosultar.Visible = false;
        //    selecionarPagto.btnExcluir.Visible = false;
        //    selecionarPagto.btnImprimir.Visible = false;
        //    DialogResult resultado = selecionarPagto.ShowDialog();
        //    if (resultado == System.Windows.Forms.DialogResult.No)
        //    {
        //        return;
        //    }
        //    else if (resultado == System.Windows.Forms.DialogResult.OK)
        //    {
        //        FormaPagamento_M pagtoSelecao;
        //        int id = selecionarPagto.formaPagamentoSelecionado.CodPagto;

        //        cod.Text = id.ToString();
        //        txt.Text = selecionarPagto.formaPagamentoSelecionado.NomPagto;
        //        pagtoSelecao = selecionarPagto.formaPagamentoSelecionado;
        //    }
        //}

        //private void PesquisaBeneficiario(TextBox txt, TextBox cod)
        //{
        //    frmSelecionarComprador selecionarBeneficiario = new frmSelecionarComprador(conexao);
        //    selecionarBeneficiario.btnAlterar.Visible = false;
        //    selecionarBeneficiario.btnCosultar.Visible = false;
        //    selecionarBeneficiario.btnExcluir.Visible = false;
        //    selecionarBeneficiario.btnImprimir.Visible = false;
        //    DialogResult resultado = selecionarBeneficiario.ShowDialog();
        //    if (resultado == System.Windows.Forms.DialogResult.No)
        //    {
        //        return;
        //    }
        //    else if (resultado == System.Windows.Forms.DialogResult.OK)
        //    {
        //        Comprador beneficiarioSelecao;
        //        int id = selecionarBeneficiario.compradorSelecionado.IdComp;

        //        cod.Text = id.ToString();
        //        txt.Text = selecionarBeneficiario.compradorSelecionado.NomComp;
        //        beneficiarioSelecao = selecionarBeneficiario.compradorSelecionado;
        //    }
        //}

        //private void PesquisaOrigemRendimento(TextBox txt, TextBox cod)
        //{
        //    frmSelecionarOrigemRendimento selecionarOrigemRendimento = new frmSelecionarOrigemRendimento(conexao);
        //    selecionarOrigemRendimento.btnAlterar.Visible = false;
        //    selecionarOrigemRendimento.btnCosultar.Visible = false;
        //    selecionarOrigemRendimento.btnExcluir.Visible = false;
        //    selecionarOrigemRendimento.btnImprimir.Visible = false;
        //    DialogResult resultado = selecionarOrigemRendimento.ShowDialog();
        //    if (resultado == System.Windows.Forms.DialogResult.No)
        //    {
        //        return;
        //    }
        //    else if (resultado == System.Windows.Forms.DialogResult.OK)
        //    {
        //        OrigemRendimento origemRendimentoSelecao;
        //        int id = selecionarOrigemRendimento.origemRendimentoSelecionada.IdOri;
        //        cod.Text = id.ToString();
        //        txt.Text = selecionarOrigemRendimento.origemRendimentoSelecionada.OriRend;
        //        origemRendimentoSelecao = selecionarOrigemRendimento.origemRendimentoSelecionada;
        //    }
        //}

        private void CalculoFormaPagto()
        {
            double valorReceb, valor1, valor2, valor3;
            valorReceb = Convert.ToDouble(txtValor.Text);
            valor1 = Convert.ToDouble(txtValPagto1.Text);

            if (txtValPagto3.Visible == false)
            {
                valor2 = valorReceb - valor1;

                txtValPagto2.Text = string.Format("{0:F}", valor2);
            }

            else
            {
                valor2 = Convert.ToDouble(txtValPagto2.Text);

                valor3 = valorReceb - valor1 - valor2;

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

        private int SequenceIdLanc(LancamentoRendimento_M lancamentoRendimento_M)
        {
            return lancamentoRendimento_M.SeqIdRend = new LancamentoRendimento_N(conexao).NewID();
        }

        private int SequenceIdRec(Recebimento_M recebimento_M)
        {
            return recebimento_M.SeqIdReceb = new Recebimento_N(conexao).NewID();
        }

        private void ParamentrosInserirAlterarLanc(LancamentoRendimento_M lancamentoRendimento_M)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                lancamentoRendimento_M.SeqIdRend = Convert.ToInt32(SequenceIdLanc(lancamentoRendimento_M));
                lancamentoRendimento_M.IdRend = lancamentoRendimento_M.SeqIdRend;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                lancamentoRendimento_M.IdRend = Convert.ToInt32(txtCodigo.Text);
            }
            lancamentoRendimento_M.DataReceb = Convert.ToDateTime(txtData.Text);
            lancamentoRendimento_M.CodBenef = Convert.ToInt32(txtCodBenef.Text);
            lancamentoRendimento_M.Benef = txtBeneficiario.Text;
            lancamentoRendimento_M.CodOri = Convert.ToInt32(txtCodOri.Text);
            lancamentoRendimento_M.Origem = txtOrigem.Text;
            lancamentoRendimento_M.RendDesc = txtDescricao.Text;
            lancamentoRendimento_M.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            lancamentoRendimento_M.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            lancamentoRendimento_M.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            lancamentoRendimento_M.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private void ParamentrosInserirAlterarReceb(Recebimento_M recebimento_M)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                recebimento_M.SeqIdReceb = Convert.ToInt32(SequenceIdRec(recebimento_M));
                recebimento_M.IdReceb = recebimento_M.SeqIdReceb;
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                recebimento_M.IdReceb = Convert.ToInt32(txtIdPagto.Text);
            }
            recebimento_M.ValorTotal = txtValor.Text;
            recebimento_M.CodPagto1 = Convert.ToInt32(cmbPagto1.SelectedValue);
            if (cmbPagto2.SelectedIndex == -1)
            {
                cmbPagto2.SelectedValue = (0).ToString();
            }
            else
            {
                recebimento_M.CodPagto2 = Convert.ToInt32(cmbPagto2.SelectedValue);
            }
            if (cmbPagto3.SelectedIndex == -1)
            {
                cmbPagto3.SelectedValue = (0).ToString();
            }
            else
            {
                recebimento_M.CodPagto3 = Convert.ToInt32(cmbPagto3.SelectedValue);
            }
            recebimento_M.ValPagto1 = txtValPagto1.Text;

            if (txtValPagto2.Text == "")
            {
                txtValPagto2.Text = "0,00";
            }

            else
            {
                recebimento_M.ValPagto2 = txtValPagto2.Text;
            }

            if (txtValPagto3.Text == "")
            {
                txtValPagto3.Text = "0,00";
            }

            else
            {
                recebimento_M.ValPagto3 = txtValPagto3.Text;
            }
        }

        private void InserirAlterarRend(LancamentoRendimento_M lancamentoRendimento_M, Recebimento_M recebimento_M)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            LancamentoRendimento_N lancamentoRendimento_N = new LancamentoRendimento_N(cx);
            Recebimento_N recebimento_N = new Recebimento_N(cx);
            cx.Conectar();
            cx.IniciarTransacao();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                ParamentrosInserirAlterarLanc(lancamentoRendimento_M);
                try
                {
                    lancamentoRendimento_N.Inserir(lancamentoRendimento_M);
                    recebimento_M.IdRecebPagto = lancamentoRendimento_M.IdRend;
                    ParamentrosInserirAlterarReceb(recebimento_M);
                    recebimento_N.Inserir(recebimento_M);
                    cx.TerminarTransacao();
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + lancamentoRendimento_M.IdRend);
                    this.DialogResult = DialogResult.Yes;
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível inserir o registro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cx.CancelarTransacao();
                }
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                ParamentrosInserirAlterarLanc(lancamentoRendimento_M);
                DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        lancamentoRendimento_N.Alterar(lancamentoRendimento_M);
                        ParamentrosInserirAlterarReceb(recebimento_M);
                        recebimento_M.IdRecebPagto = lancamentoRendimento_M.IdRend;
                        recebimento_N.Alterar(recebimento_M);
                        cx.TerminarTransacao();
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + lancamentoRendimento_M.IdRend);
                        this.DialogResult = DialogResult.Yes;
                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível alterar Recebimento Rendimento: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                        cx.CancelarTransacao();
                    }
                }
            }
            cx.Desconectar();
        }

        private bool ValidaValores()
        {
            if (txtValPagto1.Text == "" || txtValPagto1.Text == "0,00")
            {
                MFMessageBox.Show("Valor não pode ser 0,00, Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }      

            if (Convert.ToDouble(txtValPagto1.Text) + Convert.ToDouble(txtValPagto2.Text) > Convert.ToDouble(txtValor.Text))
            {
                MFMessageBox.Show("O valor preenchido é maior que o Valor de Rendimento, Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (Convert.ToDouble(txtValPagto1.Text) + Convert.ToDouble(txtValPagto2.Text) > Convert.ToDouble(txtValor.Text))
            {
                MFMessageBox.Show("O valor preenchido é maior que o Valor de Rendimento, Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }

            if (Convert.ToDouble(txtValPagto1.Text) + Convert.ToDouble(txtValPagto2.Text) + Convert.ToDouble(txtValPagto3.Text) > Convert.ToDouble(txtValor.Text))
            {
                MFMessageBox.Show("O valor preenchido é maior que o Valor de Rendimento, Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            return true;
        }

        private bool ValidaCampos()
        {
            if (txtCodOri.Text == "")
            {
                MFMessageBox.Show("O campo Origem Recebimento é obrigatório,  Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            if (txtCodBenef.Text == "")
            {
                MFMessageBox.Show("O campo Beneficiário é obrigatório,  Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            return true;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;

            if (Convert.ToDouble(txtValPagto1.Text) + Convert.ToDouble(txtValPagto2.Text) + Convert.ToDouble(txtValPagto3.Text) < Convert.ToDouble(txtValor.Text))
            {
                MFMessageBox.Show("A soma dos valores é menor que o Valor de Rendimento, Verifique!!!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (ValidaCampos() == false)
            {
                return;
            }

            if (ValidaValores() == false) 
            {
                return;
            }

            CalculoSomaPagto();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;

                LancamentoRendimento_M lancamentoRendimento_M = new LancamentoRendimento_M();
                Recebimento_M recebimento_M = new Recebimento_M();
                InserirAlterarRend(lancamentoRendimento_M, recebimento_M);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                LancamentoRendimento_M lancamentoRendimento_M = new LancamentoRendimento_M();
                Recebimento_M recebimento_M = new Recebimento_M();
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InserirAlterarRend(lancamentoRendimento_M, recebimento_M);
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
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            DialogResult = MFMessageBox.Show("Deseja Excluir o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    new Recebimento_N(cx).Excluir(pagto);
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível Excluir Recebimento vinculado ao Rendimento. Detalhes: " + pagto + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cx.CancelarTransacao();
                }

                try
                {
                    new LancamentoRendimento_N(cx).Excluir(codigo);
                    MFMessageBox.Show("Resgistro excluído! " + codigo, "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cx.TerminarTransacao();
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível Excluir o Lançamento da Rendimento. Detalhes: " + "Código: " + codigo + "  " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cx.CancelarTransacao();
                }
                cx.Desconectar();
            }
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

        private void txtValor_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValor);
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void btnAddDesp1_Click_1(object sender, EventArgs e)
        {
            if (ValidaValores() == false) return;
            if (cmbPagto1.Text == "")
            {
                MFMessageBox.Show("Informar Forma de Pagamento 1 antes de adicionar Forma de Pagamento 2", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbPagto1.Focus();
                return;
            }
            if (txtValPagto1.Text == txtValor.Text)
            {
                MFMessageBox.Show("Valor Total do Rendimento já Preenchido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            cmbPagto2.Visible = true;
            lblFormaPagto2.Visible = true;
            btnAddDesp2.Visible = true;
            btnDelDesp2.Visible = true;
            txtSifrao2.Visible = true;
            txtValPagto2.Visible = true;
            CalculoFormaPagto();
        }

        private void btnAddDesp2_Click(object sender, EventArgs e)
        {
            if (cmbPagto2.Text == "")
            {
                MFMessageBox.Show("Informar Forma de Pagamento 2 antes de adicionar Forma de Pagamento 3", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbPagto2.Focus();
                return;
            }
            cmbPagto3.Visible = true;
            lblFormaPagto3.Visible = true;
            txtSifrao3.Visible = true;
            txtValPagto3.Visible = true;
            btnDelDesp3.Visible = true;
            CalculoFormaPagto();
        }

        private void btnDelDesp1_Click(object sender, EventArgs e)
        {
            if (cmbPagto2.Text == "")
            {
                MFMessageBox.Show("Informar Forma de Pagamento 2 antes de Remover Forma de Pagamento 1", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            cmbPagto1.SelectedIndex = -1;
            lblFormaPagto1.Visible = false;
            cmbPagto1.Visible = false;
            txtSifrao1.Visible = false;
            txtValPagto1.Visible = false;
            txtValPagto1.Text = "0,00";
            btnAddDesp1.Visible = false;
            btnDelDesp1.Visible = false;
            CalculoSomaPagto();
        }

        private void btnDelDesp2_Click(object sender, EventArgs e)
        {
            cmbPagto2.SelectedIndex = -1;
            txtValPagto2.Text = "0,00";
            cmbPagto2.Visible = false;
            lblFormaPagto2.Visible = false;
            txtSifrao2.Visible = false;
            txtValPagto2.Visible = false;
            btnAddDesp2.Visible = false;
            btnDelDesp2.Visible = false;
            txtValPagto1.Text = txtValor.Text;
            CalculoSomaPagto();
        }

        private void btnDelDesp3_Click(object sender, EventArgs e)
        {
            cmbPagto3.SelectedIndex = -1;
            txtValPagto3.Text = "0,00";
            cmbPagto3.Visible = false;
            lblFormaPagto3.Visible = false;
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

        private void txtValor_Leave(object sender, EventArgs e)
        {
            if (txtValPagto1.Text == "0,00")
            {
                txtValPagto1.Text = txtValor.Text;
                txtValPagto1.ReadOnly = false;
            }
            else
            {
                return;
            }

            CalculoSomaPagto();
        }

        private void txtValPagto1_Leave(object sender, EventArgs e)
        {
            if (ValidaValores() == false) return;

            CalculoSomaPagto();
        }

        private void txtValPagto2_Leave(object sender, EventArgs e)
        {
            if (txtValPagto2.Text != "")
            {
                if (ValidaValores() == false) return;
            }
            else
            {
                txtValPagto2.Text = "0,00";
            }
            CalculoSomaPagto();
        }

        private void txtValPagto3_Leave(object sender, EventArgs e)
        {
            if (txtValPagto3.Text != "")
            {
                if (ValidaValores() == false) return;
            }
            else
            {
                txtValPagto3.Text = "0,00";
            }
            CalculoSomaPagto();
        }

        private void txtSomaPagto_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtSomaPagto);
        }

        private void btnPesquisaBenef_Click(object sender, EventArgs e)
        {
            PesquisaBeneficiario();
        }

        private void btnPesquisaOri_Click(object sender, EventArgs e)
        {
            PesquisaOrigem();
        }
    }
}

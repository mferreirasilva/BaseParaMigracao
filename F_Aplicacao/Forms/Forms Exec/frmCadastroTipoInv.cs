using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmCadastroTipoInv : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
#pragma warning disable CS0414 // O campo "frmCadastroTipoInv.tipoRegistro" é atribuído, mas seu valor nunca é usado
        int tipoRegistro = 0;
#pragma warning restore CS0414 // O campo "frmCadastroTipoInv.tipoRegistro" é atribuído, mas seu valor nunca é usado

        private ConexaoDados conexao;
        public frmCadastroTipoInv(AcaoNaTela acaoNaTela, TipoInvestimento tipoInvestimento, ConexaoDados cx)
        {
            InitializeComponent();

            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Tipo Investimento";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
            }
            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Tipo Investimento";
                CarregarTela(tipoInvestimento);
                ActiveControl = txtDescricao;

            }
            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Tipo Investimento";
                CarregarTela(tipoInvestimento);
                txtDescricao.ReadOnly = true;
                chkAtivo.Enabled = false;
                cmbCatInv.Enabled = false;
                txtDescricao.TabStop = false;
                txtDescricao.BackColor = Color.White;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(TipoInvestimento tipoInvestimento)
        {
            cmbCatInv.SelectedIndex = -1;
            txtCodigo.Text = tipoInvestimento.IdTipInv.ToString();
            txtDescricao.Text = tipoInvestimento.TipInvDsc;
            cmbCatInv.Text = tipoInvestimento.TipInvCat;
            if (tipoInvestimento.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            txtuserlanc.Text = tipoInvestimento.CodUserLanc.ToString();
            txtdatalanc.Text = tipoInvestimento.DataLanc.ToString();
            txtuseralt.Text = tipoInvestimento.CodUserAlt.ToString();
            txtdataalt.Text = tipoInvestimento.DataAlt.ToString();
        }

        private int NewIdSequence(TipoInvestimento tipoInvestimento)
        {
            return tipoInvestimento.SeqIdTipoInv = new TipoInvestimento_N(conexao).NewID();
        }

        private void ConverterDados(TipoInvestimento tipoInvestimento)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(tipoInvestimento);
                tipoInvestimento.IdTipInv = tipoInvestimento.SeqIdTipoInv;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                tipoInvestimento.IdTipInv = Convert.ToInt32(txtCodigo.Text);
            }
            tipoInvestimento.TipInvDsc = txtDescricao.Text;
            if (cmbCatInv.SelectedIndex != -1)
            {
                tipoInvestimento.TipInvCat = cmbCatInv.Text;
            }
            else
            {
                tipoInvestimento.TipInvDsc = null;

            }
            tipoInvestimento.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            tipoInvestimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            tipoInvestimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            tipoInvestimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            tipoInvestimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private bool ValidaDados()
        {
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            else if (cmbCatInv.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento da Categoria Investimento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbCatInv.Focus();
                return true;
            }
            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            TipoInvestimento tipoInvestimento = new TipoInvestimento();
            TipoInvestimento_N tipoInvestimento_N = new TipoInvestimento_N(conexao);
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                if (ValidaDados() == true)
                {
                    return;
                }
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                try
                {
                    ConverterDados(tipoInvestimento);
                    tipoInvestimento_N.Inserir(tipoInvestimento);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + tipoInvestimento.SeqIdTipoInv.ToString());
                    this.DialogResult = DialogResult.Yes;
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível inserir. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                }
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        ConverterDados(tipoInvestimento);
                        tipoInvestimento_N.Alterar(tipoInvestimento);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + tipoInvestimento.IdTipInv.ToString());
                        this.DialogResult = DialogResult.Yes;
                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível alterar o registro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                    }
                }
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

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }
    }
}

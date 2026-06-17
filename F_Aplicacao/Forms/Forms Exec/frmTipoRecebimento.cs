using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmTipoRecebimento : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        private ConexaoDados conexao;
        public frmTipoRecebimento(AcaoNaTela acaoNaTela, TipoRecebimento tipoRecebimento, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            SelectThemeColor();

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                lblTituloForm.Text = "Inserir Tipo Recebimento";
                ActiveControl = txtDesc;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                lblTituloForm.Text = "Alterar Tipo Recebimento";
               // txtDesc.PlaceholderText = "";
                CarregarTela(tipoRecebimento);
                ActiveControl = btnCancelar;
           
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                lblTituloForm.Text = "Consultar Tipo Recebimento";
                CarregarTela(tipoRecebimento);
                //txtDescricao.ReadOnly = true;
                txtDesc.TabStop = false;
                txtDesc.BackColor = Color.White;
                btnSalvar1.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }

        }

        private void SelectThemeColor()
        {
            panelTitleBar.BackColor = ThemeColor.ColorTheme();
            chkAtivo.BackColor = ThemeColor.ColorThemeSegundario();
        }

        private void CarregarTela(TipoRecebimento tipoRecebimento)
        {
            txtCod.Texts = tipoRecebimento.IdTipRec.ToString();
            txtDesc.Texts = tipoRecebimento.TipRecDsc;
            txtDesc.Text = tipoRecebimento.TipRecDsc;
            txtDesc.Focus();
            //txtDesc.PlaceholderText = tipoRecebimento.TipRecDsc;
            //txtDesc.PlaceholderColor = Color.Black;
            txtuserlanc.Text = tipoRecebimento.CodUserLanc.ToString();
            txtdatalanc.Text = tipoRecebimento.DataLanc.ToString();
            txtuseralt.Text = tipoRecebimento.CodUserAlt.ToString();
            txtdataalt.Text = tipoRecebimento.DataAlt.ToString();
        }

        private int SequenceID(TipoRecebimento tipoRecebimento)
        {
            return tipoRecebimento.SeqIdTipoRec = new TipoRecebimento_N(conexao).NewID();
        }

        private void ConverterDados(TipoRecebimento tipoRecebimento)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
               SequenceID(tipoRecebimento);
                tipoRecebimento.IdTipRec = tipoRecebimento.SeqIdTipoRec;
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                tipoRecebimento.IdTipRec = Convert.ToInt32(txtCod.Text);
            }
            tipoRecebimento.TipRecDsc = txtDesc.Text;
            tipoRecebimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            tipoRecebimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            tipoRecebimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            tipoRecebimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private void Gravar()
        {
            TipoRecebimento tipoRecebimento = new TipoRecebimento();
            TipoRecebimento_N tipoRecebimento_N = new TipoRecebimento_N(conexao);
            dataHora = DateTime.Now;
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                if (txtDesc.Texts == null)
                {
                    MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtDesc.Focus();
                    return;
                }
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                ConverterDados(tipoRecebimento);

                try
                {
                    tipoRecebimento_N.Inserir(tipoRecebimento);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + tipoRecebimento.SeqIdTipoRec.ToString()
                        );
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
                ConverterDados(tipoRecebimento);

                try
                {
                    tipoRecebimento_N.Alterar(tipoRecebimento);
                    MFMessageBox.Show("Registro alterado com sucesso. Código: " + tipoRecebimento.IdTipRec.ToString()
                        );
                    this.DialogResult = DialogResult.Yes; ;
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível alterar o registro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSalvar1_Click(object sender, EventArgs e)
        {
            Gravar();
        }
    }
}

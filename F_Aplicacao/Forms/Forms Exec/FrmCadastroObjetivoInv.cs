using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class FrmCadastroObjetivoInv : Form
    {
        private ConexaoDados conexao;
        public ObjetivoInv objetivoInvSelecionado { get; set; }
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        
        public FrmCadastroObjetivoInv(AcaoNaTela acaoNaTela, ObjetivoInv objetivoInv, ConexaoDados cx)
        {
            InitializeComponent();

            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Objetivo Investimento";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
                txtVlrAtual.Enabled = true;
                txtDataAnalise.Text = null;
                txtDataAnalise.Enabled = false;
                txtVlrAtual.ReadOnly = true;
                CarregaEmpresa();
                cmbEmprPad.SelectedValue = frmLogin.CodEmprLogada.ToString();
                cmbEmprPad.Text = frmLogin.AbrevEmprLogada;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Objetivo Investimento";
                txtDataAnalise.Enabled = false;
                txtVlrAtual.ReadOnly = true;
                CarregarTela(objetivoInv);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Objetivo Investimento";
                CarregarTela(objetivoInv);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtVlrObj.ReadOnly = true;
                txtDataLimite.Enabled = false;
                txtDataAnalise.Enabled = false;
                txtVlrAtual.ReadOnly = true;
                chkAtivo.Enabled = false;
                btnGravar.Visible = false;
                txtDescricao.BackColor = Color.White;
                txtVlrObj.BackColor = Color.White;
                txtVlrAtual.BackColor = Color.White;
                txtDataLimite.BackColor = Color.White;
                txtDataAnalise.BackColor = Color.White;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(ObjetivoInv objetivoInv)
        {
            CarregaEmpresa();
            txtCodigo.Text = objetivoInv.IdObjInv.ToString();
            txtDescricao.Text = objetivoInv.ObjDesc;
            txtVlrObj.Text = objetivoInv.ObjVlr.ToString();
            txtVlrAtual.Text = objetivoInv.ObjVlrAtual.ToString();
            txtDataLimite.Text = objetivoInv.ObjDataLimite.ToString();
            if (!string.IsNullOrWhiteSpace(objetivoInv.ObjDataAnalise))
            {
                txtDataAnalise.Text = objetivoInv.ObjDataAnalise.ToString();
            }

            if (objetivoInv.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            if (objetivoInv.CodEmpr > 0)
            {
                cmbEmprPad.Text = objetivoInv.AbrevEmpr;
                cmbEmprPad.SelectedValue = objetivoInv.CodEmpr.ToString();
            }
            else
            {
                cmbEmprPad.SelectedValue = frmLogin.CodEmprLogada;
            }
            txtuserlanc.Text = objetivoInv.CodUserLanc.ToString();
            txtdatalanc.Text = objetivoInv.DataLanc.ToString();
            txtuseralt.Text = objetivoInv.CodUserAlt.ToString();
            txtdataalt.Text = objetivoInv.DataAlt.ToString();
        }

        private void CarregaEmpresa()
        {
            var usuario_N = new Usuario_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbEmprPad.DataSource = usuario_N.CarregaEmpresa();
            cmbEmprPad.DisplayMember = "Abrev_Empr";
            cmbEmprPad.ValueMember = "Cod_Empr";
        }

        private int NewIdSequence(ObjetivoInv objetivoInv)
        {
            return objetivoInv.SeqIdObjInv = new ObjetivoInv_N(conexao).NewID();
        }

        //Converte os dados para inserção ou alteração no BD
        private void ConverterDados(ObjetivoInv objetivoInv)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(objetivoInv);
                objetivoInv.IdObjInv = objetivoInv.SeqIdObjInv;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                objetivoInv.IdObjInv = Convert.ToInt32(txtCodigo.Text);
            }
            objetivoInv.CodEmpr = Convert.ToInt32(cmbEmprPad.SelectedValue?.ToString());
            objetivoInv.ObjDesc = txtDescricao.Text;
            objetivoInv.ObjVlr = Convert.ToDecimal(txtVlrObj.Text);
            objetivoInv.ObjVlrAtual = Convert.ToDecimal(txtVlrAtual.Text);
            objetivoInv.ObjDataLimite = Convert.ToDateTime(txtDataLimite.Text);
            objetivoInv.ObjDataAnalise = txtDataAnalise.Text;
            objetivoInv.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            objetivoInv.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            objetivoInv.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            objetivoInv.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            objetivoInv.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private bool ValidaDados()
        {
            dataHora = DateTime.Now;
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            if (txtVlrObj.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Valor Objetivo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            if (Convert.ToDateTime(txtDataLimite.Text) < Convert.ToDateTime(dataHora.ToShortDateString()) )
            {
                MFMessageBox.Show("A data do objetivo deve ser maior que a data atual", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDataLimite.Focus();
                return true;
            }

            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            ObjetivoInv objetivoInv = new ObjetivoInv();
            ObjetivoInv_N objetivoInv_N = new ObjetivoInv_N(conexao);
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
                    ConverterDados(objetivoInv);
                    objetivoInv_N.Inserir(objetivoInv);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + objetivoInv.SeqIdObjInv.ToString());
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
                        ConverterDados(objetivoInv);
                        objetivoInv_N.Alterar(objetivoInv);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + objetivoInv.IdObjInv.ToString());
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

        private void txtVlrObj_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtVlrObj);
        }

        private void txtVlrAtual_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtVlrAtual);
        }

        private void cmbEmprPad_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtDataAnalise_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDataAnalise_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Char.IsNumber(e.KeyChar) == true)
            {
                switch ( txtDataAnalise.TextLength)
                {
                    case 0:
                         txtDataAnalise.Text = "";
                        break;
                    case 2:
                         txtDataAnalise.Text =  txtDataAnalise.Text + "/";
                         txtDataAnalise.SelectionStart = 4;
                        break;
                    case 5:
                         txtDataAnalise.Text =  txtDataAnalise.Text + "/";
                         txtDataAnalise.SelectionStart = 9;
                        break;
                }
            }
            if (Char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}

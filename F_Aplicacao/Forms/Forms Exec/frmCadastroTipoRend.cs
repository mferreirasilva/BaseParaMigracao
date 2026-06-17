using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Consultas;
using System.Runtime.InteropServices;

namespace F_Aplicacao.Forms.Forms_Exec
{
#pragma warning disable IDE1006 // Estilos de Nomenclatura
    public partial class frmCadastroTipoRend : Form
#pragma warning restore IDE1006 // Estilos de Nomenclatura
    {
#pragma warning disable IDE0044 // Adicionar modificador somente leitura
        AcaoNaTela acaoNaTelaSelecionada;
#pragma warning restore IDE0044 // Adicionar modificador somente leitura
        DateTime dataHora;
#pragma warning disable IDE0044 // Adicionar modificador somente leitura
        private ConexaoDados conexao;
#pragma warning restore IDE0044 // Adicionar modificador somente leitura
        public frmCadastroTipoRend(AcaoNaTela acaoNaTela, TipoRecebimento tipoRecebimento, ConexaoDados cx)
        {
            InitializeComponent();
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            pnlTitle.BackColor = ThemeColor.ColorTheme();        

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                //this.Text = "Inserir Tipo Investimento";
                ActiveControl = txtDescricao;
                //chkAtivo.Checked = true;
                lblTitle.Text = "Cadastro Tipo Rendimento -  Novo";
            }
            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                lblTitle.Text = "Cadastro Tipo Rendimento -  Alterar";
                CarregarTela(tipoRecebimento);
                ActiveControl = txtDescricao;

            }
            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                lblTitle.Text = "Cadastro Tipo Rendimento -  Consultar";
                CarregarTela(tipoRecebimento);
                txtDescricao.Enabled = false;
                chkAtivo.Enabled = false;
                txtDescricao.TabStop = false;
                txtDescricao.BackColor = Color.White;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        //Drag
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMenssage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);


        private void CarregarTela(TipoRecebimento tipoRecebimento)
        {
            txtCodigo.Texts = tipoRecebimento.IdTipRec.ToString();
            txtDescricao.Texts = tipoRecebimento.TipRecDsc;
            if (tipoRecebimento.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            txtuserlanc.Text = tipoRecebimento.CodUserLanc.ToString();
            txtdatalanc.Text = tipoRecebimento.DataLanc.ToString();
            txtuseralt.Text = tipoRecebimento.CodUserAlt.ToString();
            txtdataalt.Text = tipoRecebimento.DataAlt.ToString();
        }

        private int NewIdSequence(TipoRecebimento tipoRecebimento)
        {
            return tipoRecebimento.SeqIdTipoRec = new TipoRecebimento_N(conexao).NewID();
        }

        private void ConverterDados(TipoRecebimento tipoRecebimento)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(tipoRecebimento);
                tipoRecebimento.IdTipRec = tipoRecebimento.SeqIdTipoRec;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                tipoRecebimento.IdTipRec = Convert.ToInt32(txtCodigo.Texts);
            }
            tipoRecebimento.TipRecDsc = txtDescricao.Texts;
            tipoRecebimento.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            tipoRecebimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            tipoRecebimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            tipoRecebimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            tipoRecebimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private bool ValidaDados()
        {
            if (txtDescricao.Texts == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            TipoRecebimento tipoRecebimento = new TipoRecebimento();
            TipoRecebimento_N tipoRecebimento_N = new TipoRecebimento_N(conexao);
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
                    ConverterDados(tipoRecebimento);
                    tipoRecebimento_N.Inserir(tipoRecebimento);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + tipoRecebimento.SeqIdTipoRec.ToString(),"Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.Yes;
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
                DialogResult = MFMessageBox.Show("Deseja Alterar o registro ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        ConverterDados(tipoRecebimento);
                        tipoRecebimento_N.Alterar(tipoRecebimento);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + tipoRecebimento.IdTipRec.ToString(),"Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (txtDescricao.Texts != "")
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

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnGravar_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            Gravar();
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnCancelar_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            Cancelar();
        }
        private void btnMinimized_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximized_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void frmCadastroTipoRend_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3)
            {
                Gravar();
            }
            if (e.KeyCode == Keys.F9)
            {
                Cancelar();
            }
        }

        private void pnlTitle_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMenssage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}

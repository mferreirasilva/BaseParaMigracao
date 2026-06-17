using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmCadastroUsuario : Form
    {
        private ConexaoDados conexao;
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
#pragma warning disable CS0169 // O campo "frmCadastroUsuario.descCarregada" nunca é usado
        string descCarregada;
#pragma warning restore CS0169 // O campo "frmCadastroUsuario.descCarregada" nunca é usado
        public frmCadastroUsuario(AcaoNaTela acaoNaTela, Usuario usuario, ConexaoDados cx)
        {
            InitializeComponent();

            this.conexao = cx;

            this.acaoNaTelaSelecionada = acaoNaTela;
 
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Usuário";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
                CarregaEmpresa();
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Usuário";
                CarregarTela(usuario);
                txtLogin.Enabled = false;
                ActiveControl = txtDescricao;
                txtLogin.ReadOnly = true;
                txtLogin.BackColor = Color.White;
                txtLogin.Cursor = Cursors.No;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Usuário";
                CarregarTela(usuario);
                txtDescricao.ReadOnly = true;
                txtLogin.ReadOnly = true;
                txtSenha.ReadOnly = true;
                cmbEmprPad.Enabled = false;
                cmbPerfil.Enabled = false;
                chkAtivo.Enabled = false;
                chkReset.Enabled = false;
                txtDescricao.TabStop = false;
                txtLogin.TabStop = false;
                txtSenha.TabStop = false;
                cmbPerfil.TabStop = false;
                chkAtivo.TabStop = false;
                txtDescricao.BackColor = Color.White;
                txtLogin.BackColor = Color.White;
                txtSenha.BackColor = Color.White;
                cmbEmprPad.BackColor = Color.White;
                cmbPerfil.BackColor = Color.White;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(Usuario usuario)
        {
            CarregaEmpresa();
            txtCodigo.Text = usuario.IdUser.ToString();
            txtDescricao.Text = usuario.NomeUser;
            txtLogin.Text = usuario.LoginUser;
           // txtSenha.Text = usuario.SenhaUser;
            cmbPerfil.SelectedIndex = usuario.CodPerfil;
            if (usuario.CodEmpr > 0)
            {
                cmbEmprPad.Text = usuario.AbrevEmpr;
                cmbEmprPad.SelectedValue = usuario.CodEmpr.ToString();
            }
            else
            {
                cmbEmprPad.SelectedIndex = -1;
            }

            if (usuario.StatusUser == true)//Ativo = 1 Inativo = 0
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;

            if (usuario.ResetUser == true)//Reset de senha ativado
                chkReset.Checked = true;
            else chkReset.Checked = false;
            txtuserlanc.Text = usuario.User_Lanc.ToString();
            txtdatalanc.Text = usuario.Dt_Lanc.ToString();
            txtuseralt.Text = usuario.User_Alt.ToString();
            txtdataalt.Text = usuario.Dt_Alt.ToString();

        }

        private void CarregaEmpresa()
        {
            var usuario_N = new Usuario_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbEmprPad.DataSource = usuario_N.CarregaEmpresa();
            cmbEmprPad.DisplayMember = "Abrev_Empr";
            cmbEmprPad.ValueMember = "Cod_Empr";
        }

        private int NewIdSequence(Usuario usuario)
        {
            return usuario.IdSeqUser = Convert.ToInt32(new Usuario_N(conexao).NewID());
        }

        private bool ValidaCadastroExistente()
        {
            var usuario_N = new Usuario_N(conexao);
            var usuario_A = new Usuario_A(conexao);
            if (this.acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                int r = 0;
                if (txtLogin.Text == "")
                {
                    return false;
                }
                r = Convert.ToInt32(usuario_N.VerificaLogin(txtLogin.Text));
                if (r > 0)
                {
                    return true;
                }
            }

            /*
            if (this.acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                int r = 0;
                r = Convert.ToInt32(usuario_N.VerificaLogin(txtLogin.Text));
                if (txtDescricao.Text != descCarregada)
                {
                    if (r > 0)
                    {
                        MFMessageBox.Show("Já existe um registro com esse nome, Código: " + txtLogin.Text + ".", "Verificação de Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                }
            }
            */
            return false;

        }
     
        private void ConverterDados(Usuario usuario)
        {
            var senhaDigitda = txtSenha.Text;
            usuario.NomeUser = txtDescricao.Text;
            usuario.LoginUser = txtLogin.Text;
            usuario.SenhaUser = Criptografia.HashMD5(senhaDigitda);
            usuario.CodPerfil = cmbPerfil.SelectedIndex;
            usuario.CodEmpr = Convert.ToInt32(cmbEmprPad.SelectedValue?.ToString());
            usuario.StatusUser = Convert.ToBoolean(chkAtivo.CheckState);
            usuario.ResetUser = Convert.ToBoolean(chkReset.CheckState);
            usuario.User_Alt = frmLogin.CodUserLogado;
            usuario.Dt_Alt = DateTime.Now;

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(usuario);
                usuario.IdUser = usuario.IdSeqUser;
                usuario.Dt_Lanc = Convert.ToDateTime(txtdatalanc.Text);
                usuario.User_Lanc = frmLogin.CodUserLogado;
            }
            else
            {
                usuario.IdUser = Convert.ToInt32(txtCodigo.Text);
            }

        }

        private void Gravar()
        {       
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Nome.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return;
            }
            if (txtLogin.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Login.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtLogin.Focus();
                return;
            }
            if (txtSenha.Text == "" && acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Senha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtSenha.Focus();
                return;
            }
            if (cmbPerfil.SelectedIndex == -1)
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Perfil.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtSenha.Focus();
                return;
            }
            if (ValidaCadastroExistente() == true)
            {
                MFMessageBox.Show("Já existe um registro com esse nome, verifique !", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            dataHora = DateTime.Now;
            var usuario = new Usuario();
            var usuario_N = new Usuario_N(conexao);
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {        
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;            
                ConverterDados(usuario);         
                try
                {
                    usuario_N.Inserir(usuario);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + usuario.IdUser.ToString());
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
                ConverterDados(usuario);              
                try
                {
                    usuario_N.Alterar(usuario);
                    MFMessageBox.Show("Registro alterado com sucesso. Código: " + usuario.IdUser.ToString());
                    this.DialogResult = DialogResult.Yes; ;
                    if (usuario.IdUser == frmLogin.CodUserLogado)
                    {
                        int recarregarMenu = 1;
                        frmLogin.CodPerfilLogado = usuario.CodPerfil;
                        frmLogin conectarLogin = new frmLogin(recarregarMenu);
                        conectarLogin.ShowDialog();
                        conectarLogin.Hide();

                    }
                }
                catch(Exception ex)
                {
                    MFMessageBox.Show("Não foi possível alterar o registro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                }
            }
        }

        private void Cancelar()
        {
            if (txtDescricao.Text != "" && txtLogin.Text != "" && txtSenha.Text != "" && btnCancelar.Text != "       Fechar")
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

        private void frmCadastroUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                Gravar();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}

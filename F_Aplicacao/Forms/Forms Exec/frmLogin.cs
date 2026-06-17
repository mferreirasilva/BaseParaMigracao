using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmLogin :Form
    {
        //private ConexaoDados conexao;
        public static int CodEmprLogada { get; set; }
        public static string AbrevEmprLogada { get; set; }
        public static int CodUserLogado { get; set; }
        public static string UserLogado { get; set; }
        public static int CodPerfilLogado { get; set; }
        public static string PerfilLogado { get; set; }
        int trocaUsuario = 0;
        int chamadaExterna = 0;

        public Color ColorTop { get; set; }
        public Color ColorBottom { get; set; }

        public frmLogin(int tipoChamada)
        {
            InitializeComponent();

            if (tipoChamada > 0)
            {
                chamadaExterna = tipoChamada;
            }
            txtlogin.Focus();
            txtlogin.BorderColor = ThemeColor.ColorTheme();
            txtsenha.BorderColor = ThemeColor.ColorTheme();
            txtlogin.BorderFocusColor = ThemeColor.ColorBorderFocus();
            txtsenha.BorderFocusColor = ThemeColor.ColorBorderFocus();

            CarregaDados();

            trocaUsuario = CodEmprLogada;
        }

        private bool CarregaDados()
        {
            //Verifica Conexão com o Banco de Dados
            try
            {
                StreamReader arquivo = new StreamReader("ConfiguracaoBD.txt");
                DadosDaConexao.servidor = arquivo.ReadLine();
                DadosDaConexao.banco = arquivo.ReadLine();
                DadosDaConexao.usuario = arquivo.ReadLine();
                DadosDaConexao.senha = arquivo.ReadLine();
                arquivo.Close();
                //Testar a Conexão
                SqlConnection cnn = new SqlConnection();
                cnn.ConnectionString = DadosDaConexao.StringDaConexao;
                cnn.Open();
                cnn.Close();
                return true;
            }
            catch (SqlException)
            {
                MFMessageBox.Show("Erro ao se conectar no Banco de Dados. \n" +
                                "Acesse as configurações do Banco de Dados e informe os parâmetros de conexão.",
                                "Valida Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            catch (Exception ex)
            {
                MFMessageBox.Show(ex.Message);
                return false;
            }
        }


        public object Conectar()
        {
            var login_n = new Login_N();
            List<Login> loginUser = new List<Login>();
            var senhaDigitda = txtsenha.Texts;
            Login login = new Login();

            login.Usuario = txtlogin.Texts;
            login.Senha = Criptografia.HashMD5(senhaDigitda);

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            int r = 0;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            if (txtlogin.Texts == "")
            {
                MFMessageBox.Show("Informe o usuário !", "A T E N Ç Ã O", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (txtsenha.Texts == "")
            {
                MFMessageBox.Show("Informe a senha !", "A T E N Ç Ã O", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            //r = Convert.ToInt32(login_n.Conectar(login.Usuario, login.Senha));

            //if (r > 0)
            //{
            //    this.Hide();
            //    frmMenu menu = new frmMenu();
            //    menu.Closed += (s, args) => this.Close();
            //    menu.Show();

            //    return true;
            //}
            int usuarioValido = 0;

            loginUser = login_n.Conectar(login.Usuario, login.Senha);
          
            if (loginUser != null)
            {
                usuarioValido = loginUser.Count;

                if (usuarioValido > 0)
                {
                    foreach (Login listaLogin in loginUser)
                    {
                        CodUserLogado = listaLogin.CodUser;
                        UserLogado = listaLogin.Usuario;
                        CodEmprLogada = listaLogin.CodEmpr;
                        AbrevEmprLogada = listaLogin.AbrevEmpr;
                        CodPerfilLogado = listaLogin.CodPerfil;
                        switch (CodPerfilLogado)
                        {
                            case 0:
                                PerfilLogado = "Padrão";
                                break;
                            case 1:
                                PerfilLogado = "Administrador";
                                break;
                            case 2:
                                PerfilLogado = "Master";
                                break;

                            default:
                                PerfilLogado = "Padrão";
                                break;
                        }
                    }

                    this.Hide();
                    if (trocaUsuario == 0)
                    {
                        frmMenu menu = new frmMenu(chamadaExterna);
                        //frmMenuFlow menu = new frmMenuFlow();
                        menu.Closed += (s, args) => this.Close();
                        menu.Show();
                    }
                    else
                    {
                        frmMenu.PerfilAlterado = PerfilLogado;
                    }
                    return true;
                }
            }

            MFMessageBox.Show("Usuário e senha inválidos !", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtsenha.Text = "";
            txtsenha.Focus();
            return false;

        }

        private void txtsenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Conectar();
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Conectar();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
             Application.Exit();
        }
    }
}

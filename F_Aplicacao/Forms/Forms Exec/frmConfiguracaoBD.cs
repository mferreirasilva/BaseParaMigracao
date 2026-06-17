using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C_Acesso_a_Dados;
using System.Data.SqlClient;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmConfiguracaoBD : Form
    {
        public frmConfiguracaoBD()
        {
            InitializeComponent();
        }

        private void frmConfiguracaoBD_Load(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void CarregaDados()
        {
            try
            {
                StreamReader arquivo = new StreamReader("ConfiguracaoBD.txt");
                txtServidor.Text = arquivo.ReadLine();
                txtBD.Text = arquivo.ReadLine();
                txtUser.Text = arquivo.ReadLine();
                txtSenha.Text = arquivo.ReadLine();
                arquivo.Close();
            }
            catch (Exception ex)
            {
                MFMessageBox.Show(ex.Message);
            }
        }
        private void Salvar()
        {
            if (Testar() == false)
            {
                return;
            }
            try
            {
                StreamWriter arquivo = new StreamWriter("ConfiguracaoBD.txt", false);
                arquivo.WriteLine(txtServidor.Text);
                arquivo.WriteLine(txtBD.Text);
                arquivo.WriteLine(txtUser.Text);
                arquivo.WriteLine(txtSenha.Text);
                arquivo.Close();
                MFMessageBox.Show(" Dados de Conexão Gravados com Sucesso.", "Valida Conexão", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MFMessageBox.Show(ex.Message);
            }
        }

        private bool Testar()
        {
            try
            {
                DadosDaConexao.servidor = txtServidor.Text;
                DadosDaConexao.banco = txtBD.Text;
                DadosDaConexao.usuario = txtUser.Text;
                DadosDaConexao.senha = txtSenha.Text;
                SqlConnection cnn = new SqlConnection();
                cnn.ConnectionString = DadosDaConexao.StringDaConexao;
                cnn.Open();
                cnn.Close();
                return true;
            }
            catch (SqlException)
            {
                MFMessageBox.Show("Erro ao se conectar no Banco de Dados. \n" +
                                "Verifique os Dados Informados!", "Valida Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            catch (Exception ex)
            {
                MFMessageBox.Show(ex.Message);
                return false;
            }
        }
             
        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Salvar();
        }
      
        private void btnTestar_Click(object sender, EventArgs e)
        {
            if(Testar() == true)
            {
                MFMessageBox.Show("Teste de Conexão Efetuado com Sucesso. Clique em Salvar para gravar as novas informações!!!", "Valida Conexão", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {          
           //DialogResult dialogResult =  MFMessageBox.Show("Feche o Sistema e entre novamente para carregar as novas Configurações do Banco de Dados!", "Valida Conexão", MessageBoxButtons.OK, MessageBoxIcon.Information);
           //if (dialogResult == DialogResult.OK)
           //{
           //    this.Dispose();
           //}  
            this.Dispose();
        }        
    }
}

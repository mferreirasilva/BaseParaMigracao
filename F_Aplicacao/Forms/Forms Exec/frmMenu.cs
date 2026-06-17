using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Consultas;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmMenu : Form
    {
        public static string PerfilAlterado { get; set; }

        public frmMenu(int tipoChamada)
        {
            InitializeComponent();
            if (tipoChamada == 1)
            {
                CarregaEmpLogada();
            }



        }

#pragma warning disable CS0649 // Campo "frmMenu.conexao" nunca é atribuído e sempre terá seu valor padrão null
        private ConexaoDados conexao;
#pragma warning restore CS0649 // Campo "frmMenu.conexao" nunca é atribuído e sempre terá seu valor padrão null

        //private void CarregaTela()
        //{
        //    if (CarregaDados() == false)
        //    {
        //        menuCadastro.Enabled = false;
        //        menuLancamento.Enabled = false;
        //        menuRelatorio.Enabled = false;
        //        menuUsuarios.Enabled = false;
        //        menuSobre.Enabled = false;
        //        subMenuBackupBancoDeDados.Enabled = false;
        //    }
        //    else
        //    {
        //        menuCadastro.Enabled = true;
        //        menuLancamento.Enabled = true;
        //        menuRelatorio.Enabled = true;
        //        menuUsuarios.Enabled = true;
        //        menuSobre.Enabled = true;
        //        subMenuBackupBancoDeDados.Enabled = true;
        //    }

        //    this.Text = "Menu Principal    " + "Banco de Dados =  " + DadosDaConexao.banco;
        //}


        private void frmMenu_Load(object sender, EventArgs e)
        {
            //CarregaTela();
            // this.Text = "Menu Principal            Banco de Dados: " + DadosDaConexao.banco;
            //this.Text = "Menu Principal";
            CarregaEmpLogada();

        }

        public void CarregaEmpLogada()
        {
            this.Text = "Menu Principal";
            lblEmpresa.Text = frmLogin.CodEmprLogada.ToString() + " - " + frmLogin.AbrevEmprLogada.ToString();
            lbllogin.Text = frmLogin.UserLogado.ToString();
            lblBanco.Text = DadosDaConexao.banco;

            if (frmLogin.CodPerfilLogado == 0)
            {
                subMenuCadastroUsuario.Enabled = false;
                subMenuBackupBancoDeDados.Enabled = false;
                subMenuConfiguraçãoDeBancoDeDados.Enabled = false;
            }
            else
            {
                subMenuCadastroUsuario.Enabled = true;
                subMenuBackupBancoDeDados.Enabled = true;
                subMenuConfiguraçãoDeBancoDeDados.Enabled = true;
            }
        }

        #region
        //private bool CarregaDados()
        //{
        //    //Verifica Conexão com o Banco de Dados
        //    try
        //    {
        //        StreamReader arquivo = new StreamReader("ConfiguracaoBD.txt");
        //        DadosDaConexao.servidor = arquivo.ReadLine();
        //        DadosDaConexao.banco = arquivo.ReadLine();
        //        DadosDaConexao.usuario = arquivo.ReadLine();
        //        DadosDaConexao.senha = arquivo.ReadLine();
        //        arquivo.Close();
        //        //Testar a Conexão
        //        SqlConnection cnn = new SqlConnection();
        //        cnn.ConnectionString = DadosDaConexao.StringDaConexao;
        //        cnn.Open();
        //        cnn.Close();
        //        return true;
        //    }
        //    catch (SqlException)
        //    {
        //        MFMessageBox.Show("Erro ao se conectar no Banco de Dados. \n" +
        //                        "Acesse as configurações do Banco de Dados e informe os parâmetros de conexão.",
        //                        "Valida Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }

        //    catch (Exception ex)
        //    {
        //        MFMessageBox.Show(ex.Message);
        //        return false;
        //    }
        //}
        #endregion

        private void subMenuCategoria_Click(object sender, EventArgs e)
        {
            FrmSelecionarCategoria selecionarCategoria = new FrmSelecionarCategoria(AcaoNaTela.Consultar, conexao);
            selecionarCategoria.Show();
        }

        private void subMenuDespesa_Click(object sender, EventArgs e)
        {
            frmSelecionarDespesa selecionarDespesa = new frmSelecionarDespesa(AcaoNaTela.Consultar, conexao);
            selecionarDespesa.ShowDialog();
            selecionarDespesa.Dispose();
        }

        private void subMenuComprador_Click(object sender, EventArgs e)
        {
            frmSelecionarComprador selecionarComprador = new frmSelecionarComprador(conexao);
            selecionarComprador.ShowDialog();
            selecionarComprador.Dispose();
        }

        private void subMenuFormaDePagamento_Click(object sender, EventArgs e)
        {
            frmSelecionarFormaPagto selecionarFormaPagto = new frmSelecionarFormaPagto(AcaoNaTela.Consultar, conexao);
            selecionarFormaPagto.ShowDialog();
            selecionarFormaPagto.Dispose();
        }

        private void subMenuOrigemRendimento_Click(object sender, EventArgs e)
        {
            frmSelecionarOrigemRendimento selecionarOrigemRendimento = new frmSelecionarOrigemRendimento(conexao);
            selecionarOrigemRendimento.ShowDialog();
            selecionarOrigemRendimento.Dispose();
        }

        private void subMenuLançamentoDespesa_Click(object sender, EventArgs e)
        {
            frmSelecionarLancamentoDespesa selecionarlancamentoDespesa = new frmSelecionarLancamentoDespesa(conexao);
            selecionarlancamentoDespesa.ShowDialog();
            selecionarlancamentoDespesa.Dispose();
        }

        private void subMenuLançamentoRendimentos_Click(object sender, EventArgs e)
        {
            frmSelecionarLancamentoRendimento selecionarLancamentosRendimentos = new frmSelecionarLancamentoRendimento(conexao);
            selecionarLancamentosRendimentos.ShowDialog();
            selecionarLancamentosRendimentos.Dispose();
        }

        private void subMenuPainelDespesa_Click(object sender, EventArgs e)
        {
            frmPainelLancamentoDespesa selecionarPainelLacamentoDespesa = new frmPainelLancamentoDespesa(conexao);
            selecionarPainelLacamentoDespesa.ShowDialog();
            selecionarPainelLacamentoDespesa.Dispose();
        }

        private void subMenuPainelRendimentos_Click(object sender, EventArgs e)
        {

        }

        private void subMenuPainelDespesasVencidas_Click(object sender, EventArgs e)
        {
            frmPainelDespesasVenc painelDespesasVenc = new frmPainelDespesasVenc(conexao);
            painelDespesasVenc.ShowDialog();
            painelDespesasVenc.Dispose();
        }

        private void painelMetaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPainelMeta selecionarPainelMeta = new frmPainelMeta(conexao);
            selecionarPainelMeta.ShowDialog();
            selecionarPainelMeta.Dispose();
        }

        private void subMenuCadastroUsuario_Click(object sender, EventArgs e)
        {
            if (frmLogin.CodPerfilLogado == 0)
            {
                MFMessageBox.Show("Usuário sem permissão de acesso", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmSelecionarUsuario selecionarUsuario = new frmSelecionarUsuario(conexao);
            selecionarUsuario.ShowDialog();
            selecionarUsuario.Dispose();

        }

        private void subMenuControleDeAcesso_Click(object sender, EventArgs e)
        {

        }

        private void subMenuTrocarUsuario_Click(object sender, EventArgs e)
        {
            int chamadaExterna = 1;
            frmLogin conectarLogin = new frmLogin(chamadaExterna);
            conectarLogin.ShowDialog();
            conectarLogin.Hide();

            CarregaEmpLogada();
        }

        private void subMenuConfiguraçãoDeBancoDeDados_Click(object sender, EventArgs e)
        {
            frmConfiguracaoBD configuracaoBD = new frmConfiguracaoBD();
            DialogResult dialogResult = configuracaoBD.ShowDialog();
            if (dialogResult == DialogResult.Cancel)
            {
                frmMenu_Load(sender, e);
            }
        }


        public void menuSair_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MFMessageBox.Show("Tem certeza que deseja Finalizar o Sistema?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
            {
                return;
            }
            else
            {
                Application.Exit();
            }
        }

        private void corretoraMenu_Click(object sender, EventArgs e)
        {
            frmSelecionarCorretora selecionarCorretora = new frmSelecionarCorretora(AcaoNaTela.Consultar, conexao);
            selecionarCorretora.ShowDialog();
            selecionarCorretora.Dispose();
        }

        private void tipoInvestimentoMenuItem_Click(object sender, EventArgs e)
        {
            frmSelecionarTipoInvestimento selecionarTipoInvestimento = new frmSelecionarTipoInvestimento(conexao);
            selecionarTipoInvestimento.ShowDialog();
            selecionarTipoInvestimento.Dispose();
        }


        private void lançamentoInvestimentoMenu_Click(object sender, EventArgs e)
        {
            frmSelecionarLancamentoInvestimento selecionarLancamentoInvestimento = new frmSelecionarLancamentoInvestimento(conexao);
            selecionarLancamentoInvestimento.ShowDialog();
            selecionarLancamentoInvestimento.Dispose();
        }

        private void objetivoMenu_Click(object sender, EventArgs e)
        {
            frmSelecionarObjInv selecionarObjetivoInvestimento = new frmSelecionarObjInv(AcaoNaTela.Consultar, conexao);
            selecionarObjetivoInvestimento.ShowDialog();
            selecionarObjetivoInvestimento.Dispose();
        }

        private void produtoInvestimentoMenu_Click(object sender, EventArgs e)
        {
            frmSelecionarProdutoInv selecionarInvestimento = new frmSelecionarProdutoInv(AcaoNaTela.Consultar, conexao);
            selecionarInvestimento.ShowDialog();
            selecionarInvestimento.Dispose();
        }

        private void subMenuEmpresa_Click(object sender, EventArgs e)
        {
            frmSelecionarEmpresa selecionarEmpresa = new frmSelecionarEmpresa(AcaoNaTela.Consultar, conexao);
            selecionarEmpresa.ShowDialog();
            selecionarEmpresa.Dispose();
        }

        private void lblEmpresa_DoubleClick(object sender, EventArgs e)
        {
            frmTrocarEmpresa selecionarEmpresa = new frmTrocarEmpresa(conexao);
            selecionarEmpresa.ShowDialog();
            selecionarEmpresa.Dispose();
        }

        private void statusStrip2_DoubleClick(object sender, EventArgs e)
        {
            frmTrocarEmpresa selecionarEmpresa = new frmTrocarEmpresa(conexao);
            selecionarEmpresa.ShowDialog();
            selecionarEmpresa.Dispose();
            CarregaEmpLogada();

        }

        private void subMenuTipoDespesa_Click(object sender, EventArgs e)
        {
            frmSelecionarTipoDespesa selecionarDespesa = new frmSelecionarTipoDespesa(AcaoNaTela.Consultar, conexao);
            selecionarDespesa.ShowDialog();
            selecionarDespesa.Dispose();
        }

        private void subMenuTipoRendimento_Click(object sender, EventArgs e)
        {
            frmSelecionarTipoRecebimento selecionarTipoRendimento = new frmSelecionarTipoRecebimento(conexao);
            selecionarTipoRendimento.ShowDialog();
            selecionarTipoRendimento.Dispose();
        }
    }
}

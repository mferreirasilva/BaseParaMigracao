using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmCadastroComprador : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        private ConexaoDados conexao;

        public frmCadastroComprador(AcaoNaTela acaoNaTela, Comprador comprador, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
 
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Comprador";
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Comprador";
                CarregarTela(comprador);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Comprador";
                CarregarTela(comprador);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtDescricao.BackColor = Color.White;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        //Carrega dos Dados na Tela conforme os parametros da Classe
        private void CarregarTela(Comprador comprador)
        {
            txtCodigo.Text = comprador.IdComp.ToString();
            txtDescricao.Text = comprador.NomComp;
            txtuserlanc.Text = comprador.CodUserLanc.ToString();
            txtdatalanc.Text = comprador.DataLanc.ToString();
            txtuseralt.Text = comprador.CodUserAlt.ToString();
            txtdataalt.Text = comprador.DataAlt.ToString();
        }

        private int SequenceID(Comprador comprador)
        {
            return comprador.IdComp = new Comprador_N(conexao).NewID();
        }

        //Converte os dados para inserção ou alteração no BD
        private void ConverterDados(Comprador comprador)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                SequenceID(comprador);
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                comprador.IdComp = Convert.ToInt32(txtCodigo.Text);
            }
            comprador.NomComp = txtDescricao.Text;
            comprador.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            comprador.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            comprador.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            comprador.DataAlt = Convert.ToDateTime(txtdataalt.Text);          
        }

        private void Gravar()
        {
            Comprador comprador = new Comprador();
            Comprador_N comprador_N = new Comprador_N(conexao);         
            dataHora = DateTime.Now;
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                if (txtDescricao.Text == "")
                {
                    MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtDescricao.Focus();
                    return;
                }
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                ConverterDados(comprador);
                 
                try
                {
                    comprador_N.Inserir(comprador);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + comprador.IdComp.ToString());
                    this.DialogResult = DialogResult.Yes;
                }
                catch(Exception ex)
                {
                    MFMessageBox.Show("Não foi possível inserir. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                }
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                ConverterDados(comprador);
                 
                try
                {
                    comprador_N.Alterar(comprador);
                    MFMessageBox.Show("Registro alterado com sucesso. Código: " + comprador.IdComp.ToString());
                    this.DialogResult = DialogResult.Yes; ;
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

        private void frmCadastroComprador_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                Gravar();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Cancelar();
            }
        }

        private void frmCadastroComprador_Load(object sender, EventArgs e)
        {
            txtDescricao.MaxLength = 40;
        }


    }
}

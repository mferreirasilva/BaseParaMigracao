using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmModeloCadastro : Form
    {
#pragma warning disable CS0649 // Campo "frmModeloCadastro.acaoNaTelaSelecionada" nunca é atribuído e sempre terá seu valor padrão
        AcaoNaTela acaoNaTelaSelecionada;
#pragma warning restore CS0649 // Campo "frmModeloCadastro.acaoNaTelaSelecionada" nunca é atribuído e sempre terá seu valor padrão
        //DateTime dataHora;

        public frmModeloCadastro(AcaoNaTela acaoNaTela, Variaveis variavel)
        {
            InitializeComponent();
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir - Informar o nome da tela";
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar - Informar o nome da tela ";
                CarregarTela(variavel);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Comprador - Informar o nome da tela";
                CarregarTela(variavel);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtDescricao.BackColor = Color.White;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        //Carrega dos Dados na Tela conforme os parametros da Classe
        private void CarregarTela(Variaveis variavel)
        {
            //txtCodigo.Text = variavel.IdComp.ToString();
            //txtDescricao.Text = variavel.NomComp;
            //txtuserlanc.Text = variavel.UserLanc.ToString();
            //txtdatalanc.Text = variavel.DtLanc.ToString();
            //txtuseralt.Text = variavel.UserAlt.ToString();
            //txtdataalt.Text = variavel.DtAlt.ToString();
        }

        //Converte os dados para inserção ou alteração no BD
        private void ConverterDados(Variaveis variavel)
        {
            //variavel.NomComp = txtDescricao.Text;
            //variavel.UserLanc = Convert.ToInt32(txtuserlanc.Text);
            //variavel.DtLanc = Convert.ToDateTime(txtdatalanc.Text);
            //variavel.UserAlt = Convert.ToInt32(txtuseralt.Text);
            //variavel.DtAlt = Convert.ToDateTime(txtdataalt.Text);
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                return;
            }
            else
            {
                //variavel.IdComp = Convert.ToInt32(txtCodigo.Text);
            }
        }

        private void Gravar()
        {
            //dataHora = DateTime.Now;
            //int idComprador;
            //if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            //{
            //    if (txtDescricao.Text == "")
            //    {
            //        MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //        txtDescricao.Focus();
            //        return;
            //    }
            //    txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
            //    txtdataalt.Text = txtdatalanc.Text;
            //    Comprador comprador = new Comprador();
            //    Comprador_N comprador_N = new Comprador_N();
            //    ConverterDados(comprador);
            //    string retorno = comprador_N.InsertUpdate(comprador);
            //    try
            //    {
            //        idComprador = Convert.ToInt32(retorno);
            //        MFMessageBox.Show("Registro inserido com sucesso. Código: " + idComprador.ToString());
            //        this.DialogResult = DialogResult.Yes;
            //    }
            //    catch
            //    {
            //        MFMessageBox.Show("Não foi possível inserir. Detalhes: " + retorno, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        this.DialogResult = DialogResult.No;
            //    }
            //}
            //else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            //{

            //    txtdatalanc.Text = txtdatalanc.Text;
            //    txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
            //    Comprador compradorAlterar = new Comprador();
            //    Comprador_N comprador_N = new Comprador_N();
            //    ConverterDados(compradorAlterar);
            //    string retorno = comprador_N.InsertUpdate(compradorAlterar);
            //    try
            //    {
            //        idComprador = Convert.ToInt32(retorno);
            //        MFMessageBox.Show("Registro alterado com sucesso. Código: " + idComprador.ToString());
            //        this.DialogResult = DialogResult.Yes; ;
            //    }
            //    catch
            //    {
            //        MFMessageBox.Show("Não foi possível alterar o registro. Detalhes: " + retorno, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        this.DialogResult = DialogResult.No;
            //    }
            //}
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
    }
}

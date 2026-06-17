using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Consultas;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmCadastroCorretora : Form
    {
        private ConexaoDados conexao;
        public Corretora corretoraSelecionada { get; set; }
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        public frmCadastroCorretora(AcaoNaTela acaoNaTela, Corretora corretora, ConexaoDados cx)
        {
            InitializeComponent();

            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Corretora";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Corretora";
                CarregarTela(corretora);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Corretora";
                CarregarTela(corretora);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtCodBanco.ReadOnly = true;
                txtAgencia.ReadOnly = true;
                txtConta.ReadOnly = true;
                txtCodBanco.TabStop = false;
                txtAgencia.TabStop = false;
                txtConta.TabStop = false;
                chkAtivo.Enabled = false;
                btnGravar.Visible = false;
                txtDescricao.BackColor = Color.White;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(Corretora corretora)
        {
            txtCodigo.Text = corretora.IdCorretora.ToString();
            txtDescricao.Text = corretora.DesCorretora;
            txtCodBanco.Text = corretora.Banco;
            txtAgencia.Text = corretora.Agencia;
            txtConta.Text = corretora.Conta;
            if (corretora.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            txtuserlanc.Text = corretora.CodUserLanc.ToString();
            txtdatalanc.Text = corretora.DataLanc.ToString();
            txtuseralt.Text = corretora.CodUserAlt.ToString();
            txtdataalt.Text = corretora.DataAlt.ToString();
        }

        private int NewIdSequence(Corretora Corretora)
        {
            return Corretora.SeqIdCorretora = new Corretora_N(conexao).NewID();
        }

        //Converte os dados para inserção ou alteração no BD
        private void ConverterDados(Corretora corretora)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(corretora);
                corretora.IdCorretora = corretora.SeqIdCorretora;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                corretora.IdCorretora = Convert.ToInt32(txtCodigo.Text);
            }
            corretora.DesCorretora = txtDescricao.Text;

            corretora.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            corretora.Banco = txtCodBanco.Text;
            corretora.Agencia = txtAgencia.Text;
            corretora.Conta = txtConta.Text;
            corretora.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            corretora.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            corretora.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            corretora.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private bool ValidaDados()
        {
            if (txtDescricao.Text == "")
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
            Corretora corretora = new Corretora();
            Corretora_N corretora_N = new Corretora_N(conexao);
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
                    ConverterDados(corretora);
                    corretora_N.Inserir(corretora);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + corretora.SeqIdCorretora.ToString());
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
                        ConverterDados(corretora);
                        corretora_N.Alterar(corretora);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + corretora.IdCorretora.ToString());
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }
    }
}

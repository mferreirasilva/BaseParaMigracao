using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmCadastroEmpresa : Form
    {
        private ConexaoDados conexao;
        public Empresa empresaInvSelecionada { get; set; }
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;

        public frmCadastroEmpresa(AcaoNaTela acaoNaTela, Empresa empresa, ConexaoDados cx)
        {
            InitializeComponent();

            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Empresa";
                ActiveControl = txtAbrev;
                chkAtivo.Checked = true;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Empresa";
                CarregarTela(empresa);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Empresa";
                CarregarTela(empresa);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtAbrev.ReadOnly = true;
                txtAbrev.TabStop = false;
                chkAtivo.Enabled = false;
                btnGravar.Visible = false;
                txtDescricao.BackColor = Color.White;
                txtAbrev.BackColor = Color.White;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(Empresa empresa)
        {
            txtCodigo.Text = empresa.CodEmpr.ToString();
            txtDescricao.Text = empresa.DescEmpr;
            txtAbrev.Text = empresa.AbrevEmpr;
            if (empresa.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            txtuserlanc.Text = empresa.CodUserLanc.ToString();
            txtdatalanc.Text = empresa.DataLanc.ToString();
            txtuseralt.Text = empresa.CodUserAlt.ToString();
            txtdataalt.Text = empresa.DataAlt.ToString();
        }

        private int NewIdSequence(Empresa empresa)
        {
            return empresa.SeqIdEmpr = new Empresa_N(conexao).NewID();
        }

        private void ConverterDados(Empresa empresa)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(empresa);
                empresa.CodEmpr = empresa.SeqIdEmpr;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                empresa.CodEmpr = Convert.ToInt32(txtCodigo.Text);
            }
            empresa.DescEmpr = txtDescricao.Text;
            empresa.AbrevEmpr = txtAbrev.Text;
            empresa.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            empresa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            empresa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            empresa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            empresa.DataAlt = Convert.ToDateTime(txtdataalt.Text);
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

            if (txtAbrev.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Abreviação.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtAbrev.Focus();
                return true;
            }

            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            Empresa empresa = new Empresa();
            Empresa_N empresa_N = new Empresa_N(conexao);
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
                    ConverterDados(empresa);
                    empresa_N.Inserir(empresa);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + empresa.SeqIdEmpr.ToString());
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
                        ConverterDados(empresa);
                        empresa_N.Alterar(empresa);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + empresa.CodEmpr.ToString());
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

    }
}

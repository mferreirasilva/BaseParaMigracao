using C_Acesso_a_Dados;
using C_Modelo;
using C_Negocios;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public partial class frmCadastroFormaPagto : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        public ConexaoDados conexao;
        string descCarregada;

        public frmCadastroFormaPagto(AcaoNaTela acaoNaTela, FormaPagamento_M formaPagamento_M, ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
            this.acaoNaTelaSelecionada = acaoNaTela;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Forma de Pagamento";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Forma de Pagamento";
                CarregarTela(formaPagamento_M);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Forma de Pagamento";
                CarregarTela(formaPagamento_M);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtDescricao.BackColor = Color.White;
                chkAtivo.Enabled = false;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(FormaPagamento_M formaPagamento_M)
        {
            txtCodigo.Text = formaPagamento_M.CodPagto.ToString();
            txtDescricao.Text = formaPagamento_M.NomPagto;
            descCarregada = txtDescricao.Text;
            if (formaPagamento_M.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            if (formaPagamento_M.TipoPagto == true)
                chkCartao.Checked = true;
            else
                chkCartao.Checked = false;
            txtuserlanc.Text = formaPagamento_M.CodUserLanc.ToString();
            txtdatalanc.Text = formaPagamento_M.DataLanc.ToString();
            txtuseralt.Text = formaPagamento_M.CodUserAlt.ToString();
            txtdataalt.Text = formaPagamento_M.DataAlt.ToString();
        }

        private void ConverterDados(FormaPagamento_M formaPagamento_M)
        {
            if (this.acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(formaPagamento_M);
                formaPagamento_M.CodPagto = formaPagamento_M.IdSeq;
            }
            if (this.acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                formaPagamento_M.CodPagto = Convert.ToInt32(txtCodigo.Text);
            }
            formaPagamento_M.TipoPagto = Convert.ToBoolean(chkCartao.CheckState);
            formaPagamento_M.NomPagto = txtDescricao.Text;
            formaPagamento_M.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            formaPagamento_M.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            formaPagamento_M.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            formaPagamento_M.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            formaPagamento_M.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private int NewIdSequence(FormaPagamento_M formaPagamento_M)
        {
            return formaPagamento_M.IdSeq = Convert.ToInt32(new FormaPagamento_N(conexao).NewID());
        }

        private bool ValidaCadastroExistente()
        {
            var formaPagamento_N = new FormaPagamento_N(conexao);
            var formaPagamento_A = new FormaPagamento_A(conexao);
            if (this.acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                int r = 0;
                if (txtDescricao.Text == "")
                {
                    return false;
                }
                r = Convert.ToInt32(formaPagamento_N.VerificarNomePagto(txtDescricao.Text));
                if (r > 0)
                {
                    return true;
                }
            }

            if (this.acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                int r = 0;
                r = Convert.ToInt32(formaPagamento_N.VerificarNomePagto(txtDescricao.Text));
                if (txtDescricao.Text != descCarregada)
                {
                    if (r > 0)
                    {
                        MFMessageBox.Show("Já existe um registro com esse nome, Código: " + txtDescricao.Text + ".", "Verificação de Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                }
            }
            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            var formaPagamento_M = new FormaPagamento_M();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                if (ValidaCadastroExistente() == true)
                {
                    MFMessageBox.Show("Já existe um registro com esse nome, verifique !", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                if (txtDescricao.Text == "")
                {
                    MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtDescricao.Focus();
                    return;
                }
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                ConverterDados(formaPagamento_M);
                try
                {
                    new FormaPagamento_N(conexao).Inserir(formaPagamento_M);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + formaPagamento_M.CodPagto.ToString());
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
                if (ValidaCadastroExistente() == true)
                {
                    return;
                }
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                ConverterDados(formaPagamento_M);
                ValidaCadastroExistente();
                try
                {
                    new FormaPagamento_N(conexao).Alterar(formaPagamento_M);
                    MFMessageBox.Show("Registro alterado com sucesso. Código: " + formaPagamento_M.CodPagto.ToString());
                    this.DialogResult = DialogResult.Yes;
                }
                catch (Exception ex)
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

        private void frmCadastroFormaPagto_KeyDown(object sender, KeyEventArgs e)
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

        private void frmCadastroFormaPagto_Load(object sender, EventArgs e)
        {
            txtDescricao.MaxLength = 40;
        }
    }
}

using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Drawing;
using System.Windows.Forms;


namespace F_Aplicacao
{
    public partial class frmCadastroOrigemRendimento : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        private ConexaoDados conexao;
        public frmCadastroOrigemRendimento(AcaoNaTela acaoNaTela, OrigemRendimento origemRendimento, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            txtDescricao.MaxLength = 40;
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Cadastrar Origem Rendimento";
                ActiveControl = txtDescricao;
                CarregaComboBenef();
                cmbBenef.SelectedIndex = -1;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Origem Rendimento";
                CarregarTela(origemRendimento);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Excluir)
            {
                this.Text = "Excluir Origem Rendimento";
                ParametrosExcluirConsultar(origemRendimento);
                ActiveControl = btnCancelar;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Origem Rendimento";
                ParametrosExcluirConsultar(origemRendimento);
                ActiveControl = btnCancelar;
            }

            else if (acaoNaTela == AcaoNaTela.Null)
            {
                this.Text = "Origem Rendimento";
                ActiveControl = txtDescricao;
            }
        }

        private void ParametrosExcluirConsultar(OrigemRendimento origemRendimento)
        {
            CarregarTela(origemRendimento);
            txtCodigo.ReadOnly = true;
            txtDescricao.ReadOnly = true;
            txtDescricao.TabStop = false;
            cmbBenef.TabStop = false;
            cmbBenef.Enabled = false;
            txtCodigo.BackColor = Color.White;
            txtDescricao.BackColor = Color.White;
            cmbBenef.BackColor = Color.White;

            if (acaoNaTelaSelecionada == AcaoNaTela.Consultar)
            {
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                btnGravar.Visible = false;
                btnExcluir.Visible = true;
                btnExcluir.Focus();
            }
        }

        private void CarregaComboBenef()
        {
            var dt = new OrigemRendimento_N(conexao).CarregaBeneficiario();
            cmbBenef.DataSource = dt;
            cmbBenef.DisplayMember = "Nom_Comp";
            cmbBenef.ValueMember = "Cod_Comp";
        }

        private void CarregarTela(OrigemRendimento origemRendimento)
        {
            CarregaComboBenef();
            cmbBenef.SelectedIndex = -1;
            txtCodigo.Text = origemRendimento.IdOri.ToString();
            txtDescricao.Text = origemRendimento.OriRend;
            cmbBenef.Text = origemRendimento.NomBenef;
            txtuserlanc.Text = origemRendimento.CodUserLanc.ToString();
            txtdatalanc.Text = origemRendimento.DataLanc.ToString();
            txtuseralt.Text = origemRendimento.CodUserAlt.ToString();
            txtdataalt.Text = origemRendimento.DataAlt.ToString();
        }

        private int SequenceIdOriRend(OrigemRendimento origemRendimento)
        {
            return origemRendimento.SeqIdOriRend = new OrigemRendimento_N(conexao).NewID();
        }

        private void InserirAlterarDesp(OrigemRendimento origemRendimento)
        {
            OrigemRendimento_N origemRendimento_N = new OrigemRendimento_N(conexao);
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                SequenceIdOriRend(origemRendimento);
                origemRendimento.IdOri = origemRendimento.SeqIdOriRend;
                origemRendimento.OriRend = txtDescricao.Text;
                if (cmbBenef.Text == "")
                {
                    origemRendimento.CodBenefPref = null;
                }
                else
                {
                    origemRendimento.CodBenefPref = Convert.ToInt32(cmbBenef.SelectedValue);
                }
                origemRendimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                origemRendimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                origemRendimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                origemRendimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                try
                {
                    origemRendimento_N.Inserir(origemRendimento);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + origemRendimento.IdOri.ToString(), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.Yes;
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível inserir o Cadastro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                }
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                origemRendimento.IdOri = Convert.ToInt32(txtCodigo.Text);
                origemRendimento.OriRend = txtDescricao.Text;
                origemRendimento.CodBenefPref = Convert.ToInt32(cmbBenef.SelectedValue);
                origemRendimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
                origemRendimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
                origemRendimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
                origemRendimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
                DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        origemRendimento_N.Alterar(origemRendimento);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + origemRendimento.IdOri, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.Yes;
                    }
                    catch (Exception ex)
                    {
                        MFMessageBox.Show("Não foi possível alterar o Lançamento da Despesa: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.DialogResult = DialogResult.No;
                    }
                }
            }
        }

        private bool ValidaDados()
        {
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Descrição Obrigatória!", "Valida Dados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDescricao.Focus();
                return false;
            }
            return true;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            if (ValidaDados() == false)
            {
                return;
            }
            var origemRendimento = new OrigemRendimento();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;

                InserirAlterarDesp(origemRendimento);
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InserirAlterarDesp(origemRendimento);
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

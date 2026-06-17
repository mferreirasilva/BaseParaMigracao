using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using System.Data;
using F_Aplicacao.Classes;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmCadastroProdutoInv : Form
    {
        private ConexaoDados conexao;
        public TipoInvestimento tipoInvestimentoSelecionado { get; set; }
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
#pragma warning disable CS0169 // O campo "frmCadastroProdutoInv.catSelecionada" nunca é usado
        string catSelecionada;
#pragma warning restore CS0169 // O campo "frmCadastroProdutoInv.catSelecionada" nunca é usado

        public frmCadastroProdutoInv(AcaoNaTela acaoNaTela, ProdutoInv produtoInvestimento, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Produto Investimento";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
                CarregaComboTipoInv();
                cmbTipInv.SelectedIndex = -1;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Produto Investimento";
                CarregarTela(produtoInvestimento);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Produto Investimento";
                CarregarTela(produtoInvestimento);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                chkAtivo.Enabled = false;
                cmbTipInv.Enabled = false;
                btnGravar.Visible = false;
                txtDescricao.BackColor = Color.White;
                cmbTipInv.BackColor = Color.White;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(ProdutoInv produtoInvestimento)
        {
            CarregaComboTipoInv();
            cmbTipInv.SelectedIndex = -1;
            txtCodigo.Text = produtoInvestimento.IdPrdInv.ToString();
            txtDescricao.Text = produtoInvestimento.PrdDsc;
            cmbTipInv.SelectedValue = produtoInvestimento.PrdTipo;
            cmbTipInv.Text = produtoInvestimento.PrdDescTipo;
            txtCatInv.Text = produtoInvestimento.CatInv;

            if (produtoInvestimento.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;
            txtuserlanc.Text = produtoInvestimento.CodUserLanc.ToString();
            txtdatalanc.Text = produtoInvestimento.DataLanc.ToString();
            txtuseralt.Text = produtoInvestimento.CodUserAlt.ToString();
            txtdataalt.Text = produtoInvestimento.DataAlt.ToString();
        }

        private int NewIdSequence(ProdutoInv produtoInvestimento)
        {
            return produtoInvestimento.SeqIdProInv = new ProdutoInv_N(conexao).NewID();
        }

        private string CategoriaInv(int? codigo)
        {
            return Convert.ToString(new ProdutoInv_N(conexao).CategoriaInv(codigo));
        }

        private void ConverterDados(ProdutoInv produtoInvestimento)
        {
            int? tipoInvNull = null;
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(produtoInvestimento);
                produtoInvestimento.IdPrdInv = produtoInvestimento.SeqIdProInv;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                produtoInvestimento.IdPrdInv = Convert.ToInt32(txtCodigo.Text);
            }
            produtoInvestimento.PrdDsc = txtDescricao.Text;
            if (cmbTipInv.SelectedIndex != -1)
            {
                produtoInvestimento.PrdTipo = Convert.ToInt32(cmbTipInv.SelectedValue);
                CategoriaInv(produtoInvestimento.PrdTipo);

            }
            else
            {
                produtoInvestimento.PrdTipo = tipoInvNull;

            }
            produtoInvestimento.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            produtoInvestimento.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            produtoInvestimento.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            produtoInvestimento.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            produtoInvestimento.DataAlt = Convert.ToDateTime(txtdataalt.Text);
        }

        private bool ValidaDados()
        {
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            else if (cmbTipInv.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do Tipo Investimento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbTipInv.Focus();
                return true;
            }
            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            ProdutoInv produtoInvestimento = new ProdutoInv();
            ProdutoInv_N produtoInvestimento_N = new ProdutoInv_N(conexao);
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
                    ConverterDados(produtoInvestimento);
                    produtoInvestimento_N.Inserir(produtoInvestimento);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + produtoInvestimento.SeqIdProInv.ToString());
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
                        ConverterDados(produtoInvestimento);
                        produtoInvestimento_N.Alterar(produtoInvestimento);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + produtoInvestimento.IdPrdInv.ToString());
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

        private void CarregaComboTipoInv()
        {
            var dt = new ProdutoInv_N(conexao).CarregaTipoInvestimento();
            cmbTipInv.DataSource = dt;
            cmbTipInv.DisplayMember = "Tip_Desc";
            cmbTipInv.ValueMember = "Cod_Tipo";
            cmbTipInv.SelectedItem = "Tip_Cat";

        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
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

        private void cmbTipInv_Leave(object sender, EventArgs e)
        {
            if (cmbTipInv.SelectedIndex >= 0)
            {
                txtCatInv.Text= CategoriaInv(Convert.ToInt32(cmbTipInv.SelectedValue));
            }
        }
    }
}

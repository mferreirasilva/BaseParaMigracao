using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Forms.Forms_Consultas;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmCadastrarDespesa : Form
    {
        private ConexaoDados conexao;
        public Tipo_Despesa tipoDespesaSelecionada { get; set; }
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        public frmCadastrarDespesa(AcaoNaTela acaoNaTela, Despesa despesa, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;

            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Despesa";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
                CarregaComboComprador();
                CarregaComboTipoDespesa();
                cmbComprador.SelectedIndex = -1;
                cmbTipoDesp.SelectedIndex = 0;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Despesa";
                CarregarTela(despesa);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Despesa";
                CarregarTela(despesa);
                txtDescricao.ReadOnly = true;
                txtCodCat.ReadOnly = true;
                txtCatDesp.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtCodCat.TabStop = false;
                txtCatDesp.TabStop = false;
                cmbTipoDesp.Enabled = false;
                chkAtivo.Enabled = false;
                cmbComprador.Enabled = false;
                btnGravar.Visible = false;
                txtDescricao.BackColor = Color.White;
                txtCodCat.BackColor = Color.White;
                txtCatDesp.BackColor = Color.White;
                cmbComprador.BackColor = Color.White;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(Despesa despesa)
        {
            CarregaComboComprador();
            CarregaComboTipoDespesa();
            cmbComprador.SelectedIndex = -1;
            cmbTipoDesp.SelectedIndex = -1;
            txtCodigo.Text = despesa.IdDesp.ToString();
            txtDescricao.Text = despesa.DescDesp;
            txtCodCat.Text = despesa.IdCategoria.ToString();
            txtCatDesp.Text = despesa.DescCategoria;
            cmbComprador.Text = despesa.DescComprador;
            cmbTipoDesp.Text = despesa.NomeTipoDesp;

            if (despesa.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;

            txtuserlanc.Text = despesa.CodUserLanc.ToString();
            txtdatalanc.Text = despesa.DataLanc.ToString();
            txtuseralt.Text = despesa.CodUserAlt.ToString();
            txtdataalt.Text = despesa.DataAlt.ToString();
        }

        private int NewIdSequence(Despesa despesa)
        {
            return despesa.SeqIdDesp = new Despesa_N(conexao).NewID();
        }

        //Converte os dados para inserção ou alteração no BD
        private void ConverterDados(Despesa despesa)
        {
            int? compradorNull = null;
            int? tipoDespesaNull = null;

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(despesa);
                despesa.IdDesp = despesa.SeqIdDesp;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                despesa.IdDesp = Convert.ToInt32(txtCodigo.Text);
            }
            despesa.DescDesp = txtDescricao.Text;
            despesa.IdCategoria = Convert.ToInt32(txtCodCat.Text);

            if (cmbComprador.SelectedIndex != -1)
            {
                despesa.IdComprador = Convert.ToInt32(cmbComprador.SelectedValue);
            }
            else
            {
                despesa.IdComprador = compradorNull;

            }


            if (cmbTipoDesp.SelectedIndex != -1)
            {
                despesa.TipoDesp = Convert.ToInt32(cmbTipoDesp.SelectedValue);
            }
            else
            {
                despesa.TipoDesp = tipoDespesaNull;

            }


            despesa.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            despesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            despesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            despesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            despesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);

        }
        private bool ValidaDados()
        {
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            else if (txtCodCat.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento da Categoria.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnPesquisaCat.Focus();
                return true;
            }

            else if (cmbTipoDesp.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do Tipo de Despesa.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbTipoDesp.Focus();
                return true;
            }
            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            Despesa despesa = new Despesa();
            Despesa_N despesa_N = new Despesa_N(conexao);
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
                    ConverterDados(despesa);
                    despesa_N.Inserir(despesa);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + despesa.SeqIdDesp.ToString());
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
                        ConverterDados(despesa);
                        despesa_N.Alterar(despesa);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + despesa.IdDesp.ToString());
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

        //private void CarregaComboCategoria()
        //{
        //    var dt = new Despesa_N(conexao).CarregaCategoria();
        //    cmbCategoria.DataSource = null;
        //    cmbCategoria.DataSource = dt;
        //    cmbCategoria.ValueMember = "Cod_Cat";
        //    cmbCategoria.DisplayMember = "Cat_Desp";
        //}

        private void PesquisaCategoria()
        {
            FrmSelecionarCategoria selecionarcategoria = new FrmSelecionarCategoria(AcaoNaTela.Null, conexao);
            selecionarcategoria.btnAlterar.Visible = false;
            selecionarcategoria.btnCosultar.Visible = false;
            selecionarcategoria.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            selecionarcategoria.btnImprimir.Visible = false;
            DialogResult resultado = selecionarcategoria.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                Categoria despesaSelecao;
                int id = selecionarcategoria.categoriaSelecionada.IdCat;
                txtCodCat.Text = id.ToString();
                txtCatDesp.Text = selecionarcategoria.categoriaSelecionada.Descricao;
                despesaSelecao = selecionarcategoria.categoriaSelecionada;
            }
        }

        //private void PesquisaTipoDespesa()
        //{
        //    frmSelecionarTipoDespesa selecionarTipoDespesa = new frmSelecionarTipoDespesa(AcaoNaTela.Null, conexao);
        //    selecionarTipoDespesa.btnAlterar.Visible = false;
        //    selecionarTipoDespesa.btnCosultar.Visible = false;
        //    selecionarTipoDespesa.btnExcluir.Visible = false;
        //    //selecionarDespesa.btnnovo.Visible = false;
        //    selecionarTipoDespesa.btnImprimir.Visible = false;
        //    DialogResult resultado = selecionarTipoDespesa.ShowDialog();
        //    if (resultado == System.Windows.Forms.DialogResult.No)
        //    {
        //        return;
        //    }
        //    else if (resultado == System.Windows.Forms.DialogResult.OK)
        //    {
        //        Tipo_Despesa tipoDespesaSelecao;
        //        int id = selecionarTipoDespesa.tipoDespesaSelecionada.IdTipoDesp;
        //        txtCodCat.Text = id.ToString();
        //        txtCatDesp.Text = selecionarTipoDespesa.tipoDespesaSelecionada.DescTipoDesp;
        //        tipoDespesaSelecao = selecionarTipoDespesa.tipoDespesaSelecionada;
        //    }
        //}
        private void CarregaComboComprador()
        {
            var dt = new LancamentoRendimento_N(conexao).CarregaBeneficiario();
            cmbComprador.DataSource = dt;
            cmbComprador.DisplayMember = "Nom_Comp";
            cmbComprador.ValueMember = "Cod_Comp";
        }

        private void CarregaComboTipoDespesa()
        {
            var dt = new Despesa_N(conexao).CarregaTipoDespesa();
            cmbTipoDesp.DataSource = dt;
            cmbTipoDesp.DisplayMember = "Desc_Tipo_Desp";
            cmbTipoDesp.ValueMember = "Cod_Tipo_Desp";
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

        private void frmCadastrarDespesa_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F1)
            {
                Gravar();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Cancelar();
            }

            //if (e.KeyCode == Keys.F7)
            //{
            //    Pesquisar();
            //}
        }

        private void btnPesquisaDesp_Click(object sender, EventArgs e)
        {
            PesquisaCategoria();
        }
    }
}

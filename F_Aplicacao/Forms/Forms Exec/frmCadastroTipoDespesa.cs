using System;
using System.Drawing;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmCadastroTipoDespesa : Form
    {
        private ConexaoDados conexao;
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
        private double valorCarregadoPerc;
        public frmCadastroTipoDespesa(AcaoNaTela acaoNaTela, Tipo_Despesa tipoDespesa, ConexaoDados cx)
        {
            InitializeComponent();
            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;


            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Tipo Despesa";
                valorCarregadoPerc = 0;
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
            }

            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Tipo Despesa";
                valorCarregadoPerc = tipoDespesa.PercTipoDesp;
                CarregarTela(tipoDespesa);
                ActiveControl = txtDescricao;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Despesa";
                CarregarTela(tipoDespesa);
                txtDescricao.ReadOnly = true;
                txtDescricao.TabStop = false;
                txtPerc.ReadOnly = true;
                txtPerc.TabStop = false;
                chkAtivo.Enabled = false;
                btnGravar.Visible = false;
                txtDescricao.BackColor = Color.White;
                txtPerc.BackColor = Color.White;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(Tipo_Despesa tipoDespesa)
        {
            txtCodigo.Text = tipoDespesa.IdTipoDesp.ToString();
            txtDescricao.Text = tipoDespesa.DescTipoDesp;
            string percentualConvertido = tipoDespesa.PercTipoDesp.ToString("N2");
            txtPerc.Text = percentualConvertido;

            if (tipoDespesa.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;

            txtuserlanc.Text = tipoDespesa.CodUserLanc.ToString();
            txtdatalanc.Text = tipoDespesa.DataLanc.ToString();
            txtuseralt.Text = tipoDespesa.CodUserAlt.ToString();
            txtdataalt.Text = tipoDespesa.DataAlt.ToString();
        }

        private int NewIdSequence(Tipo_Despesa tipoDespesa)
        {
            return tipoDespesa.SeqIdTipoDesp = new Tipo_Despesa_N(conexao).NewID();
        }

        //Converte os dados para inserção ou alteração no BD
        private void ConverterDados(Tipo_Despesa tipoDespesa)
        {
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                NewIdSequence(tipoDespesa);
                tipoDespesa.IdTipoDesp = tipoDespesa.SeqIdTipoDesp;
            }
            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                tipoDespesa.IdTipoDesp = Convert.ToInt32(txtCodigo.Text);
            }
            tipoDespesa.DescTipoDesp = txtDescricao.Text;
            tipoDespesa.PercTipoDesp = Convert.ToDouble(txtPerc.Text); 
            tipoDespesa.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            tipoDespesa.CodUserLanc = Convert.ToInt32(txtuserlanc.Text);
            tipoDespesa.DataLanc = Convert.ToDateTime(txtdatalanc.Text);
            tipoDespesa.CodUserAlt = Convert.ToInt32(txtuseralt.Text);
            tipoDespesa.DataAlt = Convert.ToDateTime(txtdataalt.Text);

        }
        private bool ValidaDados()
        {
            if (txtDescricao.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtDescricao.Focus();
                return true;
            }

            else if (txtPerc.Text == "")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo percentual.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtPerc.Focus();
                return true;
            }
            else if (txtPerc.Text == "0,00" || txtPerc.Text == "0")
            {
                MFMessageBox.Show("Obrigatório o preenchimento do campo com valor maior que zero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtPerc.Focus();
                return true;
            }
            else
            {
                int percentualCad = Convert.ToInt32(new Tipo_Despesa_N(conexao).PercentualTipoDesp());

                var perc = double.TryParse(txtPerc.Text.ToString(), out var result);
                if (perc)
                {
                    int convPerc = Convert.ToInt32(result);
                    if ((percentualCad - valorCarregadoPerc + convPerc) > 100)
                    {
                        MFMessageBox.Show("A soma dos percentuais de tipo de despesa supera 100 %. Percentual digitado: " + txtPerc.Text +
                        ". " + " Percentual cadastrado considerando o percentual digitado :  " + (percentualCad - valorCarregadoPerc + convPerc) + " ."
                            , "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtPerc.Focus();
                        return true;
                    }
                }              
            }
            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;
            Tipo_Despesa tipoDespesa = new Tipo_Despesa();
            Tipo_Despesa_N tipoDespesa_N = new Tipo_Despesa_N(conexao);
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
                    ConverterDados(tipoDespesa);
                    tipoDespesa_N.Inserir(tipoDespesa);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + tipoDespesa.SeqIdTipoDesp.ToString());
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
                if (ValidaDados() == true)
                {
                    return;
                }
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                DialogResult = MFMessageBox.Show("Deseja Alterar o Registros? ", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DialogResult == System.Windows.Forms.DialogResult.Yes)
                {
                    try
                    {
                        ConverterDados(tipoDespesa);
                        tipoDespesa_N.Alterar(tipoDespesa);
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + tipoDespesa.IdTipoDesp.ToString());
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

        private void txtPerc_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBocPercentual(txtPerc);
        }

        private void txtPerc_Leave(object sender, EventArgs e)
        {
             var perc = double.TryParse(txtPerc.Text.ToString(), out var result);
            if (perc)
            {
                int convPerc = Convert.ToInt32(result);
                if (convPerc > 100)
                {
                    MFMessageBox.Show("O valor não pode ser maior que 100 %", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtPerc.Text = "0,00";
                    return;
                }
            }
            
        }
    }
}

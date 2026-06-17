using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Consultas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmTrocarEmpresa : Form
    {
        private ConexaoDados conexao;
        public Empresa empresaSelecionada { get; set; }
#pragma warning disable CS0169 // O campo "frmTrocarEmpresa.acaoNaTelaSelecionada" nunca é usado
        AcaoNaTela acaoNaTelaSelecionada;
#pragma warning restore CS0169 // O campo "frmTrocarEmpresa.acaoNaTelaSelecionada" nunca é usado
#pragma warning disable CS0169 // O campo "frmTrocarEmpresa.dataHora" nunca é usado
        DateTime dataHora;
#pragma warning restore CS0169 // O campo "frmTrocarEmpresa.dataHora" nunca é usado
        public frmTrocarEmpresa(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void PesquisaEmpresa()
        {
            frmSelecionarEmpresa frmSelecionarEmpresa = new frmSelecionarEmpresa(AcaoNaTela.Null, conexao);
            frmSelecionarEmpresa.btnAlterar.Visible = false;
            frmSelecionarEmpresa.btnCosultar.Visible = false;
            frmSelecionarEmpresa.btnExcluir.Visible = false;
            //selecionarDespesa.btnnovo.Visible = false;
            frmSelecionarEmpresa.btnImprimir.Visible = false;
            DialogResult resultado = frmSelecionarEmpresa.ShowDialog();
            if (resultado == System.Windows.Forms.DialogResult.No)
            {
                return;
            }
            else if (resultado == System.Windows.Forms.DialogResult.OK)
            {
                Empresa empresaSelecao;
                int id = frmSelecionarEmpresa.empresaSelecionada.CodEmpr;
                txtCodEmpr.Text = id.ToString();
                txtAbrevEmpr.Text = frmSelecionarEmpresa.empresaSelecionada.AbrevEmpr;
                empresaSelecao = frmSelecionarEmpresa.empresaSelecionada;
                frmLogin.CodEmprLogada = Convert.ToInt32(txtCodEmpr.Text);
                frmLogin.AbrevEmprLogada = txtAbrevEmpr.Text;

            }
        }

        private void btnPesquisaEmp_Click(object sender, EventArgs e)
        {
            PesquisaEmpresa();
        }

        private void btnTrocar_Click(object sender, EventArgs e)
        {
            Close();

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

                if (txtCodEmpr.Text != "" && txtAbrevEmpr.Text != "" && btnCancelar.Text != "       Fechar")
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

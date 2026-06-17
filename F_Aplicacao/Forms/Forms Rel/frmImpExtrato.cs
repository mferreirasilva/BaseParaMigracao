using C_Acesso_a_Dados;
using C_Negocios;
using System;
using System.Data;
using System.Windows.Forms;
using C_Modelo;

namespace F_Aplicacao
{
    public partial class frmImpExtrato : Form
    {
        private ConexaoDados conexao;
        public frmImpExtrato(ConexaoDados cx)
        {
            this.conexao = cx;
            InitializeComponent();
        }

        private void frmImpExtrato_Load(object sender, EventArgs e)
        {

            CarregaRel();
        }
        private void CarregaRel()
        {
            relExtrato rel = new relExtrato();
            var dt = new Extrato_L();
            dt = new Extrato_N(conexao).CarregaExtrato();
            rel.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rel;
        }
    }
}

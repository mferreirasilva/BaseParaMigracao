using C_Acesso_a_Dados;
using C_Negocios;
using System;
using System.Data;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.TSLV;
using System.ComponentModel;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;

namespace F_Aplicacao
{
    public partial class frmImpComprador : Form
    {
        private ConexaoDados conexao;

        public frmImpComprador(ConexaoDados cx)
        {
            this.conexao = cx;
            InitializeComponent();
        }

        private void frmImpComprador_Load(object sender, EventArgs e)
        {
            CarregaRel();        
        }
        private void CarregaRel()
        {   
            relComprador rel = new relComprador();          
            var ds = new DataSet();
            ds = new Comprador_N(conexao).RelComprador();
            rel.SetDataSource(ds.Tables[0]);
            crystalReportViewer1.ReportSource = rel;
        }
    }
}

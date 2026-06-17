using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmSelecionarProduto : Form
    {
#pragma warning disable CS0169 // O campo "frmSelecionarProduto.openCurrentChildForm" nunca é usado
        private frmSelecionarProduto openCurrentChildForm;
#pragma warning restore CS0169 // O campo "frmSelecionarProduto.openCurrentChildForm" nunca é usado
        public frmSelecionarProduto()
        {
            InitializeComponent();
        }


        private void btnNovo_Click(object sender, EventArgs e)
        {
            /*
            frmProduto frmProduto = new frmProduto();
            frmProduto.Show();
            */
            frmMenuFlow frmMenuFlow = new frmMenuFlow();
            frmProduto frmProduto = new frmProduto();
            frmMenuFlow.OpenChildForm(new frmProduto(), sender);
        }
    }
}

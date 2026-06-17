using F_Aplicacao.Forms.A_Forms_Personalizados;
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
    public partial class frmProduto : Form
    {
        public frmProduto()
        {
            InitializeComponent();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            frmMFCustonMsg msg = new frmMFCustonMsg("Pesquisa");
            msg.ShowDialog();
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            frmMFCustonMsg msg = new frmMFCustonMsg("Icone");
            msg.ShowDialog();
        }

    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmMenuExp : Form
    {
        bool siderbarExpand;
        public frmMenuExp()
        {
            InitializeComponent();
        }

        private void siderbarTime_Tick(object sender, EventArgs e)
        {

            if (siderbarExpand)
            {
                sidebar.Width -= 10;
                if (sidebar.Width == sidebar.MinimumSize.Width)
                {
                    siderbarExpand = false;
                    siderbarTime.Stop();
                }
            }
            else
            {
                btnMenu.Width += 10;
                if (sidebar.Width == sidebar.MaximumSize.Width)
                {
                    siderbarExpand = true;
                    siderbarTime.Stop();    
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            siderbarTime.Start();

        }
    }
}

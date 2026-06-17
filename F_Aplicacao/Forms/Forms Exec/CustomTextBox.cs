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
    public partial class CustomTextBox : UserControl
    {


        public CustomTextBox()
        {
            InitializeComponent();
        }
        bool isFocused = false;
        private string text = "";
        private bool pass = false;

        public string custonText
        {
            get { return text; }
            set
            {
                text = value;
                this.Invalidate();
            }
        }

        public bool Password
        {
            get { return pass; }
            set
            {
                pass = value;
                this.Invalidate();
            }
        }

        private void labelTimer_Tick(object sender, EventArgs e)
        {
            int y = lbltxt.Location.Y;
            if (isFocused == false)
            {
                y -= 2;
                lbltxt.Location = new Point(lbltxt.Location.X, y);
                if (y <= 5)
                {
                    isFocused = true;
                    labelTimer.Stop();
                    lbltxt.Font = new Font("Segoe UI", 8);
                    y = 0;
                    lbltxt.ForeColor = Color.Silver;
                }
            }
            else
            {
                y += 2;
                lbltxt.Location = new Point(lbltxt.Location.X, y);
                if (y >= 36)
                {
                    isFocused = false;
                    labelTimer.Stop();
                    lbltxt.Font = new Font("Segoe UI", 10);
                    y = 36;
                    lbltxt.ForeColor = Color.Black;
                }
            }
        }

        private void txtCustom_Enter(object sender, EventArgs e)
        {
            if (txtCustom.Text == "")
            {
                labelTimer.Start();
            }
        }

        private void txtCustom_Leave(object sender, EventArgs e)
        {
            if (txtCustom.Text == "")
            {
                labelTimer.Start();
            }
        }

        private void frmCustomTextBox_Load(object sender, EventArgs e)
        {
            if (Password == true)
            {
                txtCustom.UseSystemPasswordChar = true;
            }
        }

        private void frmCustomTextBox_Paint(object sender, PaintEventArgs e)
        {
            lbltxt.Text = txtCustom.Text;
        }
    }
}

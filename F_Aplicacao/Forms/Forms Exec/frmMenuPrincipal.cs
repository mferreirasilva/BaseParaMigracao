using FontAwesome.Sharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmMenuPrincipal : Form
    {
        //Fields
        private IconButton currentBtn;
#pragma warning disable IDE0044 // Adicionar modificador somente leitura
        private Panel lefBorderBtn;
#pragma warning restore IDE0044 // Adicionar modificador somente leitura
        private Form currentChildForm;

        //Espansão Menu
        bool menuExpand = false;
        public frmMenuPrincipal()
        {
            InitializeComponent();
#pragma warning disable IDE0017 // Simplificar a inicialização de objeto
            lefBorderBtn = new Panel();
#pragma warning restore IDE0017 // Simplificar a inicialização de objeto
            lefBorderBtn.Size = new Size(7, 60);
            panelMenu.Controls.Add(lefBorderBtn);
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            // this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;


        }

        //Drag
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMenssage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        //Structs
        private struct RGBColors
        {
            public static Color color1 = Color.FromArgb(172, 126, 141);
            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
            public static Color color7 = Color.FromArgb(99, 247, 16);

        }


        //Methods
        private void ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //Button
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(126, 158, 108);
                //currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;

                //left border button
                lefBorderBtn.BackColor = color;
                lefBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                lefBorderBtn.Visible = true;
                lefBorderBtn.BringToFront();

                //Icon Current Child Form
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = color;
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(31,30,68);
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Gainsboro;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void OpenChildForm(Form childForm)
        {
#pragma warning disable IDE0031 // Usar tratamento simplificado de nulo
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
#pragma warning restore IDE0031 // Usar tratamento simplificado de nulo
            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            this.panelDesktop.Controls.Add(childForm);
            this.panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitleChildForm.Text = childForm.Text;
        }
#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnProduto_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            ActivateButton(sender, RGBColors.color7);
            OpenChildForm(new Forms_Exec.frmProduto());

        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnCliente_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            ActivateButton(sender, RGBColors.color7);
            OpenChildForm(new Forms_Exec.frmCliente());
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnVendas_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            ActivateButton(sender, RGBColors.color7);
            OpenChildForm(new Forms_Exec.frmVendas());
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnConfig_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            ActivateButton(sender, RGBColors.color7);

        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void lblHome_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            currentChildForm.Close();
            Reset();

        }

        private void Reset()
        {
            DisableButton();
            lefBorderBtn.Visible = false;
            iconCurrentChildForm.IconChar = IconChar.HouseChimney;
            iconCurrentChildForm.IconColor = Color.DimGray;
            lblTitleChildForm.Text = "Home";
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            ReleaseCapture();
            SendMenssage(this.Handle, 0x112, 0xf012, 0);
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnClose_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            Application.Exit();
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnMaximize_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnMinimize_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            this.WindowState = FormWindowState.Minimized;
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void menuTransition_Tick(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            if (menuExpand == false)
            {
                menuContainer.Height += 10;
                if (menuContainer.Height >= 161)
                {
                    menuTransition.Stop();
                    menuExpand = true;
                }
            }
            else
            {
                menuContainer.Height -= 10;
                if (menuContainer.Height <= 50)
                {
                    menuTransition.Stop();
                    menuExpand = false;
                }
            }
        }

#pragma warning disable IDE1006 // Estilos de Nomenclatura
        private void btnCadastro_Click(object sender, EventArgs e)
#pragma warning restore IDE1006 // Estilos de Nomenclatura
        {
            menuTransition.Start();
        }
    }
}


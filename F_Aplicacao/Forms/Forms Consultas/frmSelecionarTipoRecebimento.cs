using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmSelecionarTipoRecebimento : Form
    {
        private Button currentButton;
        private Color theme = ThemeColor.ColorTheme();
        public TipoRecebimento tipoRecebimentoSelecionada { get; set; }
        private ConexaoDados conexao;
        public DataGridViewAutoSizeColumnsMode AutoSizeColumnsMode { get; set; }
        public frmSelecionarTipoRecebimento(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
            this.Text = string.Empty;
            this.ControlBox = false;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            //this.BackColor = theme;

            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            SelectThemeColor();
            Status();
        }

        //Drag
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private extern static void SendMenssage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void SelectThemeColor()
        {
            panelTitleBar.BackColor = ThemeColor.ColorTheme();
            pnlLateral.BackColor = ThemeColor.ColorTheme();
            pnlFiltros.BackColor = ThemeColor.ColorThemeSegundario();
            chkAtivo.BackColor = ThemeColor.ColorThemeSegundario();
            btnPesquisar.BackColor = ThemeColor.ColorThemeSegundario();
            lblTituloForm.ForeColor = ThemeColor.ColorFont();
            dataGrid.DefaultCellStyle.SelectionBackColor = ThemeColor.ColorTheme();

            foreach (Control previousBtn in pnlLateral.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    //previousBtn.BackColor = Color.FromArgb(60, 179, 113);
                    previousBtn.BackColor = ThemeColor.ColorTheme();
                    previousBtn.ForeColor = ThemeColor.ColorFont();
                }
            }
        }

        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentButton != (Button)btnSender)
                {
                    DisableButton();
                    currentButton = (Button)btnSender;
                    currentButton.BackColor = ThemeColor.ChangeColorBrightness(theme, -0.3);
                    currentButton.ForeColor = Color.White;
                    currentButton.Font = new System.Drawing.Font("Montserrat", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }
        private void DisableButton()
        {
            foreach (Control previousBtn in pnlLateral.Controls)
            {
                if (previousBtn.GetType() == typeof(Button))
                {
                    //previousBtn.BackColor = Color.FromArgb(60, 179, 113);
                    previousBtn.BackColor = ThemeColor.ColorTheme();
                    previousBtn.ForeColor = Color.Gainsboro;
                    previousBtn.Font = Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                }
            }
        }

        private Form activeForm = null;

        private void openChildForm(Form childForm)
        {
            if (activeForm != null) activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlCentral.Controls.Add(childForm);
            pnlCentral.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void Status()
        {
            int listarAtivos;
            if (chkAtivo.Checked == true)
                listarAtivos = 0;
            else
                listarAtivos = 1;
            CarregaDados(listarAtivos);
        }

        private void CarregaDataGrid(TipoRecebimento_C tipoRecebimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = tipoRecebimento_C;
            //dataGrid.Update();
            //dataGrid.Refresh();
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdTipRec", "TipRecDsc", "Ativo", });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Ativo" });
            // formataGridView.DefinirLarguraColunas(new List<int>() { 80, 402, 80 });
        }

        private void CarregaDados(int ativo)
        {
            TipoRecebimento_N tipoRecebimento_N = new TipoRecebimento_N(conexao);
            TipoRecebimento_C tipoRecebimento_C = new TipoRecebimento_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Texts, out codigoDigitado) == true)
            {
                tipoRecebimento_C = tipoRecebimento_N.CarregaDados(codigoDigitado, codigoDigitado.ToString(), ativo);
                CarregaDataGrid(tipoRecebimento_C);
            }

            else
            {
                tipoRecebimento_C = tipoRecebimento_N.CarregaDados(codigoNull, txtPesquisar.Texts, ativo);
                CarregaDataGrid(tipoRecebimento_C);
            }
            txtPesquisar.Focus();
        }

        //Utilizado quando outra tela acessa a Grid de despesa
        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            tipoRecebimentoSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as TipoRecebimento);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void RegistroSelecionado(AcaoNaTela acaoNaTelaSelecionada)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            TipoRecebimento tipoRecebimento = (dataGrid.SelectedRows[0].DataBoundItem as TipoRecebimento);
            frmTipoRecebimento frmTipoRecebimento = new frmTipoRecebimento(acaoNaTelaSelecionada, tipoRecebimento, conexao);
            DialogResult dialogResult = frmTipoRecebimento.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                Status();
            }
        }
        private void Novo()
        {
            frmTipoRecebimento cadastrtoTipoRecebimento = new frmTipoRecebimento(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastrtoTipoRecebimento.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                Status();
            }
        }

        private void Excluir()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            DialogResult resultado = MFMessageBox.Show("Tem certeza que deseja excluir o registro?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
            {
                return;
            }
            var tipoRecebimentoSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as TipoRecebimento);
            try
            {
                new TipoRecebimento_N(conexao).Excluir(Convert.ToInt32(tipoRecebimentoSelecionada.IdTipRec));
                MFMessageBox.Show("Registro excluído com sucesso.", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Status();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            txtPesquisar.Text = "";
        }

        #region Slibar
        /*
        //Overridden methods
        protected override void WndProc(ref Message m)
        {
            const int WM_NCCALCSIZE = 0x0083;//Standar Title Bar - Snap Window
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020; //Minimize form (Before)
            const int SC_RESTORE = 0xF120; //Restore form (Before)
            const int WM_NCHITTEST = 0x0084;//Win32, Mouse Input Notification: Determine what part of the window corresponds to a point, allows to resize the form.
            const int resizeAreaSize = 10;

            #region Form Resize
            // Resize/WM_NCHITTEST values
            const int HTCLIENT = 1; //Represents the client area of the window
            const int HTLEFT = 10;  //Left border of a window, allows resize horizontally to the left
            const int HTRIGHT = 11; //Right border of a window, allows resize horizontally to the right
            const int HTTOP = 12;   //Upper-horizontal border of a window, allows resize vertically up
            const int HTTOPLEFT = 13;//Upper-left corner of a window border, allows resize diagonally to the left
            const int HTTOPRIGHT = 14;//Upper-right corner of a window border, allows resize diagonally to the right
            const int HTBOTTOM = 15; //Lower-horizontal border of a window, allows resize vertically down
            const int HTBOTTOMLEFT = 16;//Lower-left corner of a window border, allows resize diagonally to the left
            const int HTBOTTOMRIGHT = 17;//Lower-right corner of a window border, allows resize diagonally to the right

            ///<Doc> More Information: https://docs.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest </Doc>

            if (m.Msg == WM_NCHITTEST)
            { //If the windows m is WM_NCHITTEST
                base.WndProc(ref m);
                if (this.WindowState == FormWindowState.Normal)//Resize the form if it is in normal state
                {
                    if ((int)m.Result == HTCLIENT)//If the result of the m (mouse pointer) is in the client area of the window
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32()); //Gets screen point coordinates(X and Y coordinate of the pointer)                           
                        Point clientPoint = this.PointToClient(screenPoint); //Computes the location of the screen point into client coordinates                          

                        if (clientPoint.Y <= resizeAreaSize)//If the pointer is at the top of the form (within the resize area- X coordinate)
                        {
                            if (clientPoint.X <= resizeAreaSize) //If the pointer is at the coordinate X=0 or less than the resizing area(X=10) in 
                                m.Result = (IntPtr)HTTOPLEFT; //Resize diagonally to the left
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize))//If the pointer is at the coordinate X=11 or less than the width of the form(X=Form.Width-resizeArea)
                                m.Result = (IntPtr)HTTOP; //Resize vertically up
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTTOPRIGHT;
                        }
                        else if (clientPoint.Y <= (this.Size.Height - resizeAreaSize)) //If the pointer is inside the form at the Y coordinate(discounting the resize area size)
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize horizontally to the left
                                m.Result = (IntPtr)HTLEFT;
                            else if (clientPoint.X > (this.Width - resizeAreaSize))//Resize horizontally to the right
                                m.Result = (IntPtr)HTRIGHT;
                        }
                        else
                        {
                            if (clientPoint.X <= resizeAreaSize)//Resize diagonally to the left
                                m.Result = (IntPtr)HTBOTTOMLEFT;
                            else if (clientPoint.X < (this.Size.Width - resizeAreaSize)) //Resize vertically down
                                m.Result = (IntPtr)HTBOTTOM;
                            else //Resize diagonally to the right
                                m.Result = (IntPtr)HTBOTTOMRIGHT;
                        }
                    }
                }
                return;
            }
            #endregion

            //Remove border and keep snap window
            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }

            //Keep form size when it is minimized and restored. Since the form is resized because it takes into account the size of the title bar and borders.
            if (m.Msg == WM_SYSCOMMAND)
            {
                /// <see cref="https://docs.microsoft.com/en-us/windows/win32/menurc/wm-syscommand"/>
                /// Quote:
                /// In WM_SYSCOMMAND messages, the four low - order bits of the wParam parameter 
                /// are used internally by the system.To obtain the correct result when testing 
                /// the value of wParam, an application must combine the value 0xFFF0 with the 
                /// wParam value by using the bitwise AND operator.
                int wParam = (m.WParam.ToInt32() & 0xFFF0);

                if (wParam == SC_MINIMIZE)  //Before
                    formSize = this.ClientSize;
                if (wParam == SC_RESTORE)// Restored form(Before)
                    this.Size = formSize;
            }
            base.WndProc(ref m);
        }

        private void AdjustForm()
        {
            switch (this.WindowState)
            {
                case FormWindowState.Maximized:
                    this.Padding = new Padding(0, 8, 8, 0);
                    break;
                case FormWindowState.Normal:
                    if (this.Padding.Top != borderSize)
                        this.Padding = new Padding(borderSize);
                    break;
            }
        }
        private void CollapseMenu()
        {
            if (this.panelMenu.Width > 190)
            {
                panelMenu.Width = 100;
                lblHome.Visible = false;
                btnMenu.Dock = DockStyle.Top;
                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }
            }
            else
            {
                panelMenu.Width = 200;
                lblHome.Visible = true;
                btnMenu.Dock = DockStyle.None;
                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(10, 0, 0, 0);
                }
            }
        }
    */
        #endregion
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            pnlCentral.Size = new Size(703, 400);

            Novo();

            /*
            frmTipoRecebimento cadastroTipoRec = new frmTipoRecebimento(AcaoNaTela.Inserir, null, conexao);
            //openChildForm(new frmCadastroTipoRend(AcaoNaTela.Inserir, null, conexao));

            DialogResult dialogResult = cadastroTipoRec.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                Status();
            }
            */
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            TipoRecebimento tipoRecebimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as TipoRecebimento);
            frmTipoRecebimento cadastroTipoRec = new frmTipoRecebimento(AcaoNaTela.Alterar, tipoRecebimentoSelecionado, conexao);
            //openChildForm(cadastroTipoRec);
            DialogResult dialogResult = cadastroTipoRec.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Texts = tipoRecebimentoSelecionado.IdTipRec.ToString();
                Status();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            Excluir();
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            Close();
        }

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMenssage(this.Handle, 0x112, 0xf012, 0);
        }

        private void txtPesquisar_Load(object sender, EventArgs e)
        {
            DisableButton();
            Status();
        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Status();
        }

        private void btnMaximized_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btnMinimized_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

    }
}


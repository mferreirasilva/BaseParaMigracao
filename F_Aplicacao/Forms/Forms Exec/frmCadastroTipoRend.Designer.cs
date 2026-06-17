namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class frmCadastroTipoRend
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Label13 = new System.Windows.Forms.Label();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.btnCancelar = new F_Aplicacao.Classes.MFButton();
            this.btnGravar = new F_Aplicacao.Classes.MFButton();
            this.chkAtivo = new F_Aplicacao.Classes.MFCheckBoxRounded();
            this.txtDescricao = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.txtCodigo = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.pnlTitle = new System.Windows.Forms.Panel();
            this.btnMinimized = new FontAwesome.Sharp.IconButton();
            this.btnClose = new FontAwesome.Sharp.IconButton();
            this.btnMaximized = new FontAwesome.Sharp.IconButton();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tltGravar = new System.Windows.Forms.ToolTip(this.components);
            this.tltCancelar = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            this.pnlTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.Label13);
            this.panel1.Controls.Add(this.txtdatalanc);
            this.panel1.Controls.Add(this.Label6);
            this.panel1.Controls.Add(this.txtuseralt);
            this.panel1.Controls.Add(this.Label9);
            this.panel1.Controls.Add(this.Label4);
            this.panel1.Controls.Add(this.txtuserlanc);
            this.panel1.Controls.Add(this.txtdataalt);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblDescricao);
            this.panel1.Controls.Add(this.lblCodigo);
            this.panel1.Controls.Add(this.btnCancelar);
            this.panel1.Controls.Add(this.btnGravar);
            this.panel1.Controls.Add(this.chkAtivo);
            this.panel1.Controls.Add(this.txtDescricao);
            this.panel1.Controls.Add(this.txtCodigo);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(0, 30);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(657, 130);
            this.panel1.TabIndex = 6;
            // 
            // Label13
            // 
            this.Label13.Location = new System.Drawing.Point(11, 298);
            this.Label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(170, 20);
            this.Label13.TabIndex = 18;
            this.Label13.Text = "Usuário Alteração";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label13.Visible = false;
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.BackColor = System.Drawing.Color.White;
            this.txtdatalanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdatalanc.Location = new System.Drawing.Point(346, 265);
            this.txtdatalanc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.ReadOnly = true;
            this.txtdatalanc.Size = new System.Drawing.Size(184, 26);
            this.txtdatalanc.TabIndex = 23;
            this.txtdatalanc.TabStop = false;
            this.txtdatalanc.Visible = false;
            // 
            // Label6
            // 
            this.Label6.Location = new System.Drawing.Point(342, 237);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(188, 20);
            this.Label6.TabIndex = 21;
            this.Label6.Text = "Data / Hora Lançamento";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label6.Visible = false;
            // 
            // txtuseralt
            // 
            this.txtuseralt.BackColor = System.Drawing.Color.White;
            this.txtuseralt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuseralt.Location = new System.Drawing.Point(13, 323);
            this.txtuseralt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.ReadOnly = true;
            this.txtuseralt.Size = new System.Drawing.Size(166, 26);
            this.txtuseralt.TabIndex = 17;
            this.txtuseralt.TabStop = false;
            this.txtuseralt.Text = "1";
            this.txtuseralt.Visible = false;
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(346, 301);
            this.Label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(184, 20);
            this.Label9.TabIndex = 22;
            this.Label9.Text = "Data / Hora Alteração";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label9.Visible = false;
            // 
            // Label4
            // 
            this.Label4.Location = new System.Drawing.Point(11, 237);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(170, 20);
            this.Label4.TabIndex = 19;
            this.Label4.Text = "Usuário Lançamento";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label4.Visible = false;
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.BackColor = System.Drawing.Color.White;
            this.txtuserlanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuserlanc.Location = new System.Drawing.Point(13, 262);
            this.txtuserlanc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.ReadOnly = true;
            this.txtuserlanc.Size = new System.Drawing.Size(170, 26);
            this.txtuserlanc.TabIndex = 20;
            this.txtuserlanc.TabStop = false;
            this.txtuserlanc.Text = "1";
            this.txtuserlanc.Visible = false;
            // 
            // txtdataalt
            // 
            this.txtdataalt.BackColor = System.Drawing.Color.White;
            this.txtdataalt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdataalt.Location = new System.Drawing.Point(346, 327);
            this.txtdataalt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.ReadOnly = true;
            this.txtdataalt.Size = new System.Drawing.Size(184, 26);
            this.txtdataalt.TabIndex = 24;
            this.txtdataalt.TabStop = false;
            this.txtdataalt.Tag = "AtualizarGrid";
            this.txtdataalt.Visible = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(596, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 19);
            this.label1.TabIndex = 16;
            this.label1.Text = "Ativo";
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao.Location = new System.Drawing.Point(89, 13);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(73, 19);
            this.lblDescricao.TabIndex = 15;
            this.lblDescricao.Text = "Descrição";
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodigo.Location = new System.Drawing.Point(12, 13);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(54, 19);
            this.lblCodigo.TabIndex = 14;
            this.lblCodigo.Text = "Código";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.Color.SandyBrown;
            this.btnCancelar.BackgroundColor = System.Drawing.Color.SandyBrown;
            this.btnCancelar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCancelar.BorderRadius = 7;
            this.btnCancelar.BorderSize = 0;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(537, 80);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(108, 38);
            this.btnCancelar.TabIndex = 4;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextColor = System.Drawing.Color.White;
            this.tltCancelar.SetToolTip(this.btnCancelar, "F9 - Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGravar
            // 
            this.btnGravar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGravar.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGravar.BackgroundColor = System.Drawing.Color.MediumSeaGreen;
            this.btnGravar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnGravar.BorderRadius = 7;
            this.btnGravar.BorderSize = 0;
            this.btnGravar.FlatAppearance.BorderSize = 0;
            this.btnGravar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGravar.Font = new System.Drawing.Font("Arial Narrow", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGravar.ForeColor = System.Drawing.Color.White;
            this.btnGravar.Location = new System.Drawing.Point(416, 80);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(108, 38);
            this.btnGravar.TabIndex = 3;
            this.btnGravar.Text = "Gravar";
            this.btnGravar.TextColor = System.Drawing.Color.White;
            this.tltGravar.SetToolTip(this.btnGravar, "F3 -Salvar");
            this.btnGravar.UseVisualStyleBackColor = false;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
            // 
            // chkAtivo
            // 
            this.chkAtivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Checked = true;
            this.chkAtivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAtivo.Location = new System.Drawing.Point(600, 44);
            this.chkAtivo.MinimumSize = new System.Drawing.Size(45, 22);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.OffBackColor = System.Drawing.Color.DimGray;
            this.chkAtivo.OffToggleColor = System.Drawing.Color.DarkGray;
            this.chkAtivo.OnBackColor = System.Drawing.Color.SeaGreen;
            this.chkAtivo.OnToggleColor = System.Drawing.Color.MediumSeaGreen;
            this.chkAtivo.Size = new System.Drawing.Size(45, 22);
            this.chkAtivo.TabIndex = 5;
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // txtDescricao
            // 
            this.txtDescricao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescricao.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDescricao.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.txtDescricao.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtDescricao.BorderRadius = 10;
            this.txtDescricao.BorderSize = 1;
            this.txtDescricao.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescricao.Location = new System.Drawing.Point(93, 36);
            this.txtDescricao.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescricao.Multiline = false;
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtDescricao.PasswordChar = false;
            this.txtDescricao.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtDescricao.PlaceholderText = "";
            this.txtDescricao.Size = new System.Drawing.Size(500, 37);
            this.txtDescricao.TabIndex = 2;
            this.txtDescricao.Texts = "";
            this.txtDescricao.UnderlinedStyle = false;
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.Color.PapayaWhip;
            this.txtCodigo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.txtCodigo.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtCodigo.BorderRadius = 10;
            this.txtCodigo.BorderSize = 1;
            this.txtCodigo.Enabled = false;
            this.txtCodigo.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCodigo.Location = new System.Drawing.Point(13, 36);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(4);
            this.txtCodigo.Multiline = false;
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtCodigo.PasswordChar = false;
            this.txtCodigo.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtCodigo.PlaceholderText = "";
            this.txtCodigo.Size = new System.Drawing.Size(72, 37);
            this.txtCodigo.TabIndex = 1;
            this.txtCodigo.Texts = "";
            this.txtCodigo.UnderlinedStyle = false;
            // 
            // pnlTitle
            // 
            this.pnlTitle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlTitle.Controls.Add(this.btnMinimized);
            this.pnlTitle.Controls.Add(this.btnClose);
            this.pnlTitle.Controls.Add(this.btnMaximized);
            this.pnlTitle.Controls.Add(this.lblTitle);
            this.pnlTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitle.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlTitle.Location = new System.Drawing.Point(0, 0);
            this.pnlTitle.Name = "pnlTitle";
            this.pnlTitle.Size = new System.Drawing.Size(657, 30);
            this.pnlTitle.TabIndex = 5;
            this.pnlTitle.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlTitle_MouseDown);
            // 
            // btnMinimized
            // 
            this.btnMinimized.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimized.BackColor = System.Drawing.Color.ForestGreen;
            this.btnMinimized.FlatAppearance.BorderSize = 0;
            this.btnMinimized.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimized.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnMinimized.IconColor = System.Drawing.Color.White;
            this.btnMinimized.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMinimized.IconSize = 20;
            this.btnMinimized.Location = new System.Drawing.Point(500, 0);
            this.btnMinimized.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnMinimized.Name = "btnMinimized";
            this.btnMinimized.Size = new System.Drawing.Size(52, 30);
            this.btnMinimized.TabIndex = 8;
            this.btnMinimized.UseVisualStyleBackColor = false;
            this.btnMinimized.Click += new System.EventHandler(this.btnMinimized_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Firebrick;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnClose.IconColor = System.Drawing.Color.White;
            this.btnClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClose.IconSize = 20;
            this.btnClose.Location = new System.Drawing.Point(604, 0);
            this.btnClose.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(52, 30);
            this.btnClose.TabIndex = 6;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnMaximized
            // 
            this.btnMaximized.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximized.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnMaximized.FlatAppearance.BorderSize = 0;
            this.btnMaximized.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximized.IconChar = FontAwesome.Sharp.IconChar.Navicon;
            this.btnMaximized.IconColor = System.Drawing.Color.White;
            this.btnMaximized.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnMaximized.IconSize = 20;
            this.btnMaximized.Location = new System.Drawing.Point(552, 0);
            this.btnMaximized.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnMaximized.Name = "btnMaximized";
            this.btnMaximized.Size = new System.Drawing.Size(52, 30);
            this.btnMaximized.TabIndex = 7;
            this.btnMaximized.UseVisualStyleBackColor = false;
            this.btnMaximized.Click += new System.EventHandler(this.btnMaximized_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Montserrat ExtraLight", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Black;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(59, 22);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "label1";
            // 
            // tltGravar
            // 
            this.tltGravar.Tag = "";
            // 
            // tltCancelar
            // 
            this.tltCancelar.Tag = "F9 - Cancelar";
            // 
            // frmCadastroTipoRend
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(657, 160);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlTitle);
            this.Font = new System.Drawing.Font("Modern No. 20", 8.249999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(673, 176);
            this.Name = "frmCadastroTipoRend";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCadastroTipoRend_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlTitle.ResumeLayout(false);
            this.pnlTitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtuseralt;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtuserlanc;
        internal System.Windows.Forms.MaskedTextBox txtdataalt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Label lblCodigo;
        private Classes.MFButton btnCancelar;
        private Classes.MFButton btnGravar;
        private Classes.MFCheckBoxRounded chkAtivo;
        private A_Forms_Personalizados.MFTextBoxRounded txtDescricao;
        private A_Forms_Personalizados.MFTextBoxRounded txtCodigo;
        private System.Windows.Forms.Panel pnlTitle;
        private System.Windows.Forms.Label lblTitle;
        private FontAwesome.Sharp.IconButton btnMinimized;
        private FontAwesome.Sharp.IconButton btnClose;
        private FontAwesome.Sharp.IconButton btnMaximized;
        private System.Windows.Forms.ToolTip tltGravar;
        private System.Windows.Forms.ToolTip tltCancelar;
    }
}
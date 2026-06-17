namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class frmTipoRecebimento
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
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.chkAtivo = new F_Aplicacao.Classes.MFCheckBoxRounded();
            this.txtDesc = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.txtCod = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panelTitleBar = new System.Windows.Forms.Panel();
            this.lblTituloForm = new System.Windows.Forms.Label();
            this.iconMenuTop = new FontAwesome.Sharp.IconPictureBox();
            this.btnMinimized = new FontAwesome.Sharp.IconButton();
            this.btnClose = new FontAwesome.Sharp.IconButton();
            this.btnMaximized = new FontAwesome.Sharp.IconButton();
            this.entityCommand1 = new System.Data.Entity.Core.EntityClient.EntityCommand();
            this.btnSalvar1 = new F_Aplicacao.Classes.MFButton();
            this.btnExcluir = new F_Aplicacao.Classes.MFButton();
            this.btnCancelar = new F_Aplicacao.Classes.MFButton();
            this.groupBox2.SuspendLayout();
            this.panelTitleBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconMenuTop)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtdatalanc);
            this.groupBox2.Controls.Add(this.txtuseralt);
            this.groupBox2.Controls.Add(this.txtuserlanc);
            this.groupBox2.Controls.Add(this.txtdataalt);
            this.groupBox2.Controls.Add(this.chkAtivo);
            this.groupBox2.Controls.Add(this.txtDesc);
            this.groupBox2.Controls.Add(this.txtCod);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Location = new System.Drawing.Point(13, 35);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(538, 163);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(485, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 18);
            this.label2.TabIndex = 36;
            this.label2.Text = "Ativo";
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.BackColor = System.Drawing.Color.White;
            this.txtdatalanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdatalanc.Location = new System.Drawing.Point(367, 278);
            this.txtdatalanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.ReadOnly = true;
            this.txtdatalanc.Size = new System.Drawing.Size(164, 26);
            this.txtdatalanc.TabIndex = 34;
            this.txtdatalanc.TabStop = false;
            // 
            // txtuseralt
            // 
            this.txtuseralt.BackColor = System.Drawing.Color.White;
            this.txtuseralt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuseralt.Location = new System.Drawing.Point(11, 335);
            this.txtuseralt.Margin = new System.Windows.Forms.Padding(4);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.ReadOnly = true;
            this.txtuseralt.Size = new System.Drawing.Size(148, 26);
            this.txtuseralt.TabIndex = 32;
            this.txtuseralt.TabStop = false;
            this.txtuseralt.Text = "1";
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.BackColor = System.Drawing.Color.White;
            this.txtuserlanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuserlanc.Location = new System.Drawing.Point(11, 278);
            this.txtuserlanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.ReadOnly = true;
            this.txtuserlanc.Size = new System.Drawing.Size(152, 26);
            this.txtuserlanc.TabIndex = 33;
            this.txtuserlanc.TabStop = false;
            this.txtuserlanc.Text = "1";
            // 
            // txtdataalt
            // 
            this.txtdataalt.BackColor = System.Drawing.Color.White;
            this.txtdataalt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdataalt.Location = new System.Drawing.Point(367, 334);
            this.txtdataalt.Margin = new System.Windows.Forms.Padding(4);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.ReadOnly = true;
            this.txtdataalt.Size = new System.Drawing.Size(164, 26);
            this.txtdataalt.TabIndex = 35;
            this.txtdataalt.TabStop = false;
            this.txtdataalt.Tag = "AtualizarGrid";
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Checked = true;
            this.chkAtivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAtivo.Location = new System.Drawing.Point(485, 43);
            this.chkAtivo.MinimumSize = new System.Drawing.Size(45, 22);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.OffBackColor = System.Drawing.Color.DimGray;
            this.chkAtivo.OffToggleColor = System.Drawing.Color.DarkGray;
            this.chkAtivo.OnBackColor = System.Drawing.Color.SeaGreen;
            this.chkAtivo.OnToggleColor = System.Drawing.Color.MediumSeaGreen;
            this.chkAtivo.Size = new System.Drawing.Size(45, 22);
            this.chkAtivo.TabIndex = 31;
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // txtDesc
            // 
            this.txtDesc.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtDesc.BorderColor = System.Drawing.Color.RoyalBlue;
            this.txtDesc.BorderFocusColor = System.Drawing.Color.MediumSeaGreen;
            this.txtDesc.BorderRadius = 10;
            this.txtDesc.BorderSize = 1;
            this.txtDesc.ForeColor = System.Drawing.Color.Black;
            this.txtDesc.Location = new System.Drawing.Point(11, 102);
            this.txtDesc.Margin = new System.Windows.Forms.Padding(4);
            this.txtDesc.Multiline = false;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtDesc.PasswordChar = false;
            this.txtDesc.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtDesc.PlaceholderText = "Descrição";
            this.txtDesc.Size = new System.Drawing.Size(519, 28);
            this.txtDesc.TabIndex = 30;
            this.txtDesc.Texts = "";
            this.txtDesc.UnderlinedStyle = false;
            // 
            // txtCod
            // 
            this.txtCod.BackColor = System.Drawing.Color.PapayaWhip;
            this.txtCod.BorderColor = System.Drawing.Color.RoyalBlue;
            this.txtCod.BorderFocusColor = System.Drawing.Color.MediumSeaGreen;
            this.txtCod.BorderRadius = 10;
            this.txtCod.BorderSize = 1;
            this.txtCod.Enabled = false;
            this.txtCod.Location = new System.Drawing.Point(11, 43);
            this.txtCod.Margin = new System.Windows.Forms.Padding(4);
            this.txtCod.Multiline = false;
            this.txtCod.Name = "txtCod";
            this.txtCod.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtCod.PasswordChar = false;
            this.txtCod.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtCod.PlaceholderText = "Código";
            this.txtCod.Size = new System.Drawing.Size(85, 28);
            this.txtCod.TabIndex = 29;
            this.txtCod.TabStop = false;
            this.txtCod.Texts = "";
            this.txtCod.UnderlinedStyle = false;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(6, 308);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "Usuário Alteração";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(8, 23);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 18);
            this.label5.TabIndex = 0;
            this.label5.Text = "Código";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 80);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 18);
            this.label7.TabIndex = 2;
            this.label7.Text = "Descrição";
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(362, 251);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(171, 18);
            this.label8.TabIndex = 10;
            this.label8.Text = "Data / Hora Lançamento";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(362, 307);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(164, 18);
            this.label10.TabIndex = 11;
            this.label10.Text = "Data / Hora Alteração";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(6, 251);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(151, 18);
            this.label11.TabIndex = 8;
            this.label11.Text = "Usuário Lançamento";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTitleBar
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.panelTitleBar.Controls.Add(this.lblTituloForm);
            this.panelTitleBar.Controls.Add(this.iconMenuTop);
            this.panelTitleBar.Controls.Add(this.btnMinimized);
            this.panelTitleBar.Controls.Add(this.btnClose);
            this.panelTitleBar.Controls.Add(this.btnMaximized);
            this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitleBar.Location = new System.Drawing.Point(0, 0);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.Size = new System.Drawing.Size(569, 28);
            this.panelTitleBar.TabIndex = 22;
            // 
            // lblTituloForm
            // 
            this.lblTituloForm.AutoSize = true;
            this.lblTituloForm.Font = new System.Drawing.Font("Montserrat Light", 12F);
            this.lblTituloForm.ForeColor = System.Drawing.Color.Black;
            this.lblTituloForm.Location = new System.Drawing.Point(38, 5);
            this.lblTituloForm.Name = "lblTituloForm";
            this.lblTituloForm.Size = new System.Drawing.Size(224, 22);
            this.lblTituloForm.TabIndex = 8;
            this.lblTituloForm.Text = "Cadastro Tipo Rendimento";
            // 
            // iconMenuTop
            // 
            this.iconMenuTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.iconMenuTop.Dock = System.Windows.Forms.DockStyle.Left;
            this.iconMenuTop.IconChar = FontAwesome.Sharp.IconChar.HouseChimneyCrack;
            this.iconMenuTop.IconColor = System.Drawing.Color.White;
            this.iconMenuTop.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconMenuTop.IconSize = 28;
            this.iconMenuTop.Location = new System.Drawing.Point(0, 0);
            this.iconMenuTop.Name = "iconMenuTop";
            this.iconMenuTop.Size = new System.Drawing.Size(32, 28);
            this.iconMenuTop.TabIndex = 7;
            this.iconMenuTop.TabStop = false;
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
            this.btnMinimized.Location = new System.Drawing.Point(431, 2);
            this.btnMinimized.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnMinimized.Name = "btnMinimized";
            this.btnMinimized.Size = new System.Drawing.Size(45, 25);
            this.btnMinimized.TabIndex = 5;
            this.btnMinimized.UseVisualStyleBackColor = false;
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
            this.btnClose.Location = new System.Drawing.Point(521, 2);
            this.btnClose.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(45, 25);
            this.btnClose.TabIndex = 3;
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
            this.btnMaximized.Location = new System.Drawing.Point(476, 2);
            this.btnMaximized.Margin = new System.Windows.Forms.Padding(0, 3, 0, 3);
            this.btnMaximized.Name = "btnMaximized";
            this.btnMaximized.Size = new System.Drawing.Size(45, 25);
            this.btnMaximized.TabIndex = 4;
            this.btnMaximized.UseVisualStyleBackColor = false;
            // 
            // entityCommand1
            // 
            this.entityCommand1.CommandTimeout = 0;
            this.entityCommand1.CommandTree = null;
            this.entityCommand1.Connection = null;
            this.entityCommand1.EnablePlanCaching = true;
            this.entityCommand1.Transaction = null;
            // 
            // btnSalvar1
            // 
            this.btnSalvar1.BackColor = System.Drawing.Color.SeaGreen;
            this.btnSalvar1.BackgroundColor = System.Drawing.Color.SeaGreen;
            this.btnSalvar1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSalvar1.BorderRadius = 10;
            this.btnSalvar1.BorderSize = 0;
            this.btnSalvar1.FlatAppearance.BorderSize = 0;
            this.btnSalvar1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar1.ForeColor = System.Drawing.Color.White;
            this.btnSalvar1.Location = new System.Drawing.Point(374, 212);
            this.btnSalvar1.Name = "btnSalvar1";
            this.btnSalvar1.Size = new System.Drawing.Size(86, 33);
            this.btnSalvar1.TabIndex = 19;
            this.btnSalvar1.Text = "Salvar";
            this.btnSalvar1.TextColor = System.Drawing.Color.White;
            this.btnSalvar1.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnSalvar1.UseVisualStyleBackColor = false;
            this.btnSalvar1.Click += new System.EventHandler(this.btnSalvar1_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.BackColor = System.Drawing.Color.IndianRed;
            this.btnExcluir.BackgroundColor = System.Drawing.Color.IndianRed;
            this.btnExcluir.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnExcluir.BorderRadius = 10;
            this.btnExcluir.BorderSize = 0;
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExcluir.ForeColor = System.Drawing.Color.White;
            this.btnExcluir.Location = new System.Drawing.Point(374, 212);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(86, 33);
            this.btnExcluir.TabIndex = 20;
            this.btnExcluir.Text = "Excluir";
            this.btnExcluir.TextColor = System.Drawing.Color.White;
            this.btnExcluir.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnExcluir.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnCancelar.BackgroundColor = System.Drawing.Color.RoyalBlue;
            this.btnCancelar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCancelar.BorderRadius = 10;
            this.btnCancelar.BorderSize = 0;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(466, 212);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(86, 33);
            this.btnCancelar.TabIndex = 18;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextColor = System.Drawing.Color.White;
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // frmTipoRecebimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(569, 262);
            this.ControlBox = false;
            this.Controls.Add(this.panelTitleBar);
            this.Controls.Add(this.btnSalvar1);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.groupBox2);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTipoRecebimento";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Tipo Rendimento";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panelTitleBar.ResumeLayout(false);
            this.panelTitleBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconMenuTop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip1;
#pragma warning disable CS0169 // O campo "frmTipoRendimento.txtDescricao" nunca é usado
        private A_Forms_Personalizados.MFTextBoxRounded txtDescricao;
#pragma warning restore CS0169 // O campo "frmTipoRendimento.txtDescricao" nunca é usado
#pragma warning disable CS0169 // O campo "frmTipoRendimento.txtCodigo" nunca é usado
        private A_Forms_Personalizados.MFTextBoxRounded txtCodigo;
#pragma warning restore CS0169 // O campo "frmTipoRendimento.txtCodigo" nunca é usado
#pragma warning disable CS0169 // O campo "frmTipoRendimento.mfButton1" nunca é usado
        private Classes.MFButton mfButton1;
#pragma warning restore CS0169 // O campo "frmTipoRendimento.mfButton1" nunca é usado
#pragma warning disable CS0169 // O campo "frmTipoRendimento.btnSalvar" nunca é usado
        private Classes.MFButton btnSalvar;
#pragma warning restore CS0169 // O campo "frmTipoRendimento.btnSalvar" nunca é usado
#pragma warning disable CS0169 // O campo "frmTipoRendimento.mfDropdownMenu1" nunca é usado
        private Classes.MFDropdownMenu mfDropdownMenu1;
#pragma warning restore CS0169 // O campo "frmTipoRendimento.mfDropdownMenu1" nunca é usado
#pragma warning disable CS0169 // O campo "frmTipoRendimento.mfCheckBoxRounded1" nunca é usado
        private Classes.MFCheckBoxRounded mfCheckBoxRounded1;
#pragma warning restore CS0169 // O campo "frmTipoRendimento.mfCheckBoxRounded1" nunca é usado
        private System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.Label label10;
        internal System.Windows.Forms.Label label11;
        private Classes.MFCheckBoxRounded chkAtivo;
        private A_Forms_Personalizados.MFTextBoxRounded txtDesc;
        private A_Forms_Personalizados.MFTextBoxRounded txtCod;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        internal System.Windows.Forms.TextBox txtuseralt;
        internal System.Windows.Forms.TextBox txtuserlanc;
        internal System.Windows.Forms.MaskedTextBox txtdataalt;
        private Classes.MFButton btnCancelar;
        private Classes.MFButton btnSalvar1;
        private Classes.MFButton btnExcluir;
        private System.Windows.Forms.Panel panelTitleBar;
        private FontAwesome.Sharp.IconPictureBox iconMenuTop;
        private FontAwesome.Sharp.IconButton btnMinimized;
        private FontAwesome.Sharp.IconButton btnClose;
        private FontAwesome.Sharp.IconButton btnMaximized;
        private System.Windows.Forms.Label lblTituloForm;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Data.Entity.Core.EntityClient.EntityCommand entityCommand1;
    }
}
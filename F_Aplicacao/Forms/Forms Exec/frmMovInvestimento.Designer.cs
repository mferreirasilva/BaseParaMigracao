namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class frmMovInvestimento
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
            this.pnlGridMovInv = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.btnSair = new System.Windows.Forms.Button();
            this.label26 = new System.Windows.Forms.Label();
            this.txtIdMov = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.Label13 = new System.Windows.Forms.Label();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.btnRemoverAtu = new System.Windows.Forms.Button();
            this.txtDtRendAtu = new System.Windows.Forms.DateTimePicker();
            this.label33 = new System.Windows.Forms.Label();
            this.btnIncluirAtu = new System.Windows.Forms.Button();
            this.txtCifraoAtu = new System.Windows.Forms.TextBox();
            this.lblValorBruto = new System.Windows.Forms.Label();
            this.txtValorBruto = new System.Windows.Forms.TextBox();
            this.txtCifraoBru = new System.Windows.Forms.TextBox();
            this.lblRendBruto = new System.Windows.Forms.Label();
            this.txtVlrRendBru = new System.Windows.Forms.TextBox();
            this.lblRendLiq = new System.Windows.Forms.Label();
            this.txtVlrRendLiq = new System.Windows.Forms.TextBox();
            this.txtCifraoLiq = new System.Windows.Forms.TextBox();
            this.txtCifraoVlrLiq = new System.Windows.Forms.TextBox();
            this.lblValorLiquido = new System.Windows.Forms.Label();
            this.txtValorLiquido = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtValorIni = new System.Windows.Forms.TextBox();
            this.txtCifraoIni = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblMovtoIni = new System.Windows.Forms.Label();
            this.pnlGridMovInv.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlGridMovInv
            // 
            this.pnlGridMovInv.Controls.Add(this.label5);
            this.pnlGridMovInv.Controls.Add(this.groupBox2);
            this.pnlGridMovInv.Location = new System.Drawing.Point(9, 115);
            this.pnlGridMovInv.Name = "pnlGridMovInv";
            this.pnlGridMovInv.Size = new System.Drawing.Size(707, 360);
            this.pnlGridMovInv.TabIndex = 97;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, -4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(216, 22);
            this.label5.TabIndex = 96;
            this.label5.Text = "Movimentos Investimentos";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dataGrid);
            this.groupBox2.Location = new System.Drawing.Point(3, 10);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(701, 347);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGrid.Location = new System.Drawing.Point(3, 22);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(695, 322);
            this.dataGrid.TabIndex = 0;
            this.dataGrid.DoubleClick += new System.EventHandler(this.dataGrid_DoubleClick);
            // 
            // btnSair
            // 
            this.btnSair.AccessibleDescription = "";
            this.btnSair.AccessibleName = "";
            this.btnSair.BackColor = System.Drawing.SystemColors.Control;
            this.btnSair.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSair.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnSair.Image = global::F_Aplicacao.Properties.Resources.Sair;
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSair.Location = new System.Drawing.Point(599, 480);
            this.btnSair.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(117, 40);
            this.btnSair.TabIndex = 8;
            this.btnSair.Tag = "";
            this.btnSair.Text = "     &Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // label26
            // 
            this.label26.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(12, 9);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(271, 22);
            this.label26.TabIndex = 96;
            this.label26.Text = "Informes Investimentos";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtIdMov
            // 
            this.txtIdMov.Location = new System.Drawing.Point(21, 226);
            this.txtIdMov.Name = "txtIdMov";
            this.txtIdMov.Size = new System.Drawing.Size(120, 26);
            this.txtIdMov.TabIndex = 274;
            this.txtIdMov.Text = "0";
            this.txtIdMov.Visible = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 205);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 21);
            this.label1.TabIndex = 273;
            this.label1.Text = "Id Movto";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Visible = false;
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.Location = new System.Drawing.Point(16, 149);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.Size = new System.Drawing.Size(120, 26);
            this.txtuserlanc.TabIndex = 266;
            this.txtuserlanc.Text = "1";
            this.txtuserlanc.Visible = false;
            // 
            // txtuseralt
            // 
            this.txtuseralt.Location = new System.Drawing.Point(357, 149);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.Size = new System.Drawing.Size(143, 26);
            this.txtuseralt.TabIndex = 270;
            this.txtuseralt.Text = "1";
            this.txtuseralt.Visible = false;
            // 
            // Label13
            // 
            this.Label13.Location = new System.Drawing.Point(354, 126);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(141, 23);
            this.Label13.TabIndex = 269;
            this.Label13.Text = "Usuário Alteração";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label13.Visible = false;
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(515, 128);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(147, 19);
            this.Label9.TabIndex = 271;
            this.Label9.Text = "Data / Hora Alteração";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label9.Visible = false;
            // 
            // Label6
            // 
            this.Label6.Location = new System.Drawing.Point(174, 126);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(147, 24);
            this.Label6.TabIndex = 267;
            this.Label6.Text = "Data / Hora Lançamento";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label6.Visible = false;
            // 
            // txtdataalt
            // 
            this.txtdataalt.Location = new System.Drawing.Point(518, 149);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.Size = new System.Drawing.Size(178, 26);
            this.txtdataalt.TabIndex = 272;
            this.txtdataalt.Visible = false;
            // 
            // Label4
            // 
            this.Label4.Location = new System.Drawing.Point(15, 128);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(153, 21);
            this.Label4.TabIndex = 265;
            this.Label4.Text = "Usuário Lançamento";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Label4.Visible = false;
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.Location = new System.Drawing.Point(174, 149);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.Size = new System.Drawing.Size(136, 26);
            this.txtdatalanc.TabIndex = 268;
            this.txtdatalanc.Visible = false;
            // 
            // btnRemoverAtu
            // 
            this.btnRemoverAtu.BackgroundImage = global::F_Aplicacao.Properties.Resources.Exclusao;
            this.btnRemoverAtu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRemoverAtu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemoverAtu.Location = new System.Drawing.Point(688, 69);
            this.btnRemoverAtu.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemoverAtu.Name = "btnRemoverAtu";
            this.btnRemoverAtu.Size = new System.Drawing.Size(29, 26);
            this.btnRemoverAtu.TabIndex = 7;
            this.btnRemoverAtu.UseVisualStyleBackColor = true;
            this.btnRemoverAtu.Click += new System.EventHandler(this.btnRemoverAtu_Click);
            // 
            // txtDtRendAtu
            // 
            this.txtDtRendAtu.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtDtRendAtu.Location = new System.Drawing.Point(18, 70);
            this.txtDtRendAtu.Name = "txtDtRendAtu";
            this.txtDtRendAtu.Size = new System.Drawing.Size(112, 26);
            this.txtDtRendAtu.TabIndex = 1;
            // 
            // label33
            // 
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(15, 40);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(121, 21);
            this.label33.TabIndex = 264;
            this.label33.Text = "Atualização";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnIncluirAtu
            // 
            this.btnIncluirAtu.Image = global::F_Aplicacao.Properties.Resources.Incluir;
            this.btnIncluirAtu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIncluirAtu.Location = new System.Drawing.Point(651, 69);
            this.btnIncluirAtu.Margin = new System.Windows.Forms.Padding(4);
            this.btnIncluirAtu.Name = "btnIncluirAtu";
            this.btnIncluirAtu.Size = new System.Drawing.Size(29, 26);
            this.btnIncluirAtu.TabIndex = 6;
            this.btnIncluirAtu.UseVisualStyleBackColor = true;
            this.btnIncluirAtu.Click += new System.EventHandler(this.btnIncluirAtu_Click);
            // 
            // txtCifraoAtu
            // 
            this.txtCifraoAtu.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtCifraoAtu.Location = new System.Drawing.Point(137, 70);
            this.txtCifraoAtu.Name = "txtCifraoAtu";
            this.txtCifraoAtu.ReadOnly = true;
            this.txtCifraoAtu.Size = new System.Drawing.Size(32, 26);
            this.txtCifraoAtu.TabIndex = 262;
            this.txtCifraoAtu.TabStop = false;
            this.txtCifraoAtu.Text = "R$";
            // 
            // lblValorBruto
            // 
            this.lblValorBruto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorBruto.Location = new System.Drawing.Point(136, 41);
            this.lblValorBruto.Name = "lblValorBruto";
            this.lblValorBruto.Size = new System.Drawing.Size(111, 21);
            this.lblValorBruto.TabIndex = 261;
            this.lblValorBruto.Text = "Valor Bruto";
            this.lblValorBruto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtValorBruto
            // 
            this.txtValorBruto.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtValorBruto.Location = new System.Drawing.Point(168, 70);
            this.txtValorBruto.Name = "txtValorBruto";
            this.txtValorBruto.Size = new System.Drawing.Size(84, 26);
            this.txtValorBruto.TabIndex = 2;
            this.txtValorBruto.Tag = "Valor Bruto";
            this.txtValorBruto.TextChanged += new System.EventHandler(this.txtValorBruto_TextChanged);
            this.txtValorBruto.Leave += new System.EventHandler(this.txtValorBruto_Leave);
            // 
            // txtCifraoBru
            // 
            this.txtCifraoBru.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtCifraoBru.Location = new System.Drawing.Point(379, 70);
            this.txtCifraoBru.Name = "txtCifraoBru";
            this.txtCifraoBru.ReadOnly = true;
            this.txtCifraoBru.Size = new System.Drawing.Size(32, 26);
            this.txtCifraoBru.TabIndex = 258;
            this.txtCifraoBru.TabStop = false;
            this.txtCifraoBru.Text = "R$";
            // 
            // lblRendBruto
            // 
            this.lblRendBruto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRendBruto.Location = new System.Drawing.Point(378, 41);
            this.lblRendBruto.Name = "lblRendBruto";
            this.lblRendBruto.Size = new System.Drawing.Size(111, 21);
            this.lblRendBruto.TabIndex = 256;
            this.lblRendBruto.Text = "Rend. Bruto";
            this.lblRendBruto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVlrRendBru
            // 
            this.txtVlrRendBru.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtVlrRendBru.Enabled = false;
            this.txtVlrRendBru.Location = new System.Drawing.Point(410, 70);
            this.txtVlrRendBru.Name = "txtVlrRendBru";
            this.txtVlrRendBru.Size = new System.Drawing.Size(84, 26);
            this.txtVlrRendBru.TabIndex = 4;
            this.txtVlrRendBru.TabStop = false;
            this.txtVlrRendBru.Tag = "Rend. Bruto";
            this.txtVlrRendBru.TextChanged += new System.EventHandler(this.txtVlrRendBru_TextChanged);
            // 
            // lblRendLiq
            // 
            this.lblRendLiq.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRendLiq.Location = new System.Drawing.Point(499, 41);
            this.lblRendLiq.Name = "lblRendLiq";
            this.lblRendLiq.Size = new System.Drawing.Size(98, 21);
            this.lblRendLiq.TabIndex = 257;
            this.lblRendLiq.Text = "Rend. Liquído";
            this.lblRendLiq.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVlrRendLiq
            // 
            this.txtVlrRendLiq.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtVlrRendLiq.Enabled = false;
            this.txtVlrRendLiq.Location = new System.Drawing.Point(531, 70);
            this.txtVlrRendLiq.Name = "txtVlrRendLiq";
            this.txtVlrRendLiq.Size = new System.Drawing.Size(84, 26);
            this.txtVlrRendLiq.TabIndex = 5;
            this.txtVlrRendLiq.TabStop = false;
            this.txtVlrRendLiq.Tag = "Rend. Liquído";
            this.txtVlrRendLiq.TextChanged += new System.EventHandler(this.txtVlrRendLiq_TextChanged);
            // 
            // txtCifraoLiq
            // 
            this.txtCifraoLiq.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtCifraoLiq.Location = new System.Drawing.Point(500, 70);
            this.txtCifraoLiq.Name = "txtCifraoLiq";
            this.txtCifraoLiq.ReadOnly = true;
            this.txtCifraoLiq.Size = new System.Drawing.Size(32, 26);
            this.txtCifraoLiq.TabIndex = 259;
            this.txtCifraoLiq.TabStop = false;
            this.txtCifraoLiq.Text = "R$";
            // 
            // txtCifraoVlrLiq
            // 
            this.txtCifraoVlrLiq.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtCifraoVlrLiq.Location = new System.Drawing.Point(258, 70);
            this.txtCifraoVlrLiq.Name = "txtCifraoVlrLiq";
            this.txtCifraoVlrLiq.ReadOnly = true;
            this.txtCifraoVlrLiq.Size = new System.Drawing.Size(32, 26);
            this.txtCifraoVlrLiq.TabIndex = 277;
            this.txtCifraoVlrLiq.TabStop = false;
            this.txtCifraoVlrLiq.Text = "R$";
            // 
            // lblValorLiquido
            // 
            this.lblValorLiquido.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorLiquido.Location = new System.Drawing.Point(257, 41);
            this.lblValorLiquido.Name = "lblValorLiquido";
            this.lblValorLiquido.Size = new System.Drawing.Size(111, 21);
            this.lblValorLiquido.TabIndex = 276;
            this.lblValorLiquido.Text = "Valor  Liquído";
            this.lblValorLiquido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtValorLiquido
            // 
            this.txtValorLiquido.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtValorLiquido.Location = new System.Drawing.Point(289, 70);
            this.txtValorLiquido.Name = "txtValorLiquido";
            this.txtValorLiquido.Size = new System.Drawing.Size(84, 26);
            this.txtValorLiquido.TabIndex = 3;
            this.txtValorLiquido.Tag = "Valor Liquído";
            this.txtValorLiquido.TextChanged += new System.EventHandler(this.txtValorLiquido_TextChanged);
            this.txtValorLiquido.Leave += new System.EventHandler(this.txtValorLiquido_Leave);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(513, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 21);
            this.label2.TabIndex = 279;
            this.label2.Text = "Valor Inicial";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtValorIni
            // 
            this.txtValorIni.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtValorIni.Enabled = false;
            this.txtValorIni.Location = new System.Drawing.Point(627, 6);
            this.txtValorIni.Name = "txtValorIni";
            this.txtValorIni.Size = new System.Drawing.Size(91, 26);
            this.txtValorIni.TabIndex = 278;
            this.txtValorIni.TabStop = false;
            this.txtValorIni.Tag = "";
            // 
            // txtCifraoIni
            // 
            this.txtCifraoIni.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtCifraoIni.Enabled = false;
            this.txtCifraoIni.Location = new System.Drawing.Point(596, 6);
            this.txtCifraoIni.Name = "txtCifraoIni";
            this.txtCifraoIni.ReadOnly = true;
            this.txtCifraoIni.Size = new System.Drawing.Size(32, 26);
            this.txtCifraoIni.TabIndex = 280;
            this.txtCifraoIni.TabStop = false;
            this.txtCifraoIni.Text = "R$";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(293, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(125, 21);
            this.label3.TabIndex = 281;
            this.label3.Text = "Movimento Inicial: ";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Visible = false;
            // 
            // lblMovtoIni
            // 
            this.lblMovtoIni.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMovtoIni.Location = new System.Drawing.Point(410, 9);
            this.lblMovtoIni.Name = "lblMovtoIni";
            this.lblMovtoIni.Size = new System.Drawing.Size(77, 21);
            this.lblMovtoIni.TabIndex = 282;
            this.lblMovtoIni.Text = "Sem info.";
            this.lblMovtoIni.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMovtoIni.Visible = false;
            // 
            // frmMovInvestimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(730, 525);
            this.ControlBox = false;
            this.Controls.Add(this.lblMovtoIni);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCifraoIni);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtValorIni);
            this.Controls.Add(this.txtCifraoVlrLiq);
            this.Controls.Add(this.lblValorLiquido);
            this.Controls.Add(this.txtValorLiquido);
            this.Controls.Add(this.pnlGridMovInv);
            this.Controls.Add(this.txtIdMov);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtuserlanc);
            this.Controls.Add(this.txtuseralt);
            this.Controls.Add(this.Label13);
            this.Controls.Add(this.Label9);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.txtdataalt);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.txtdatalanc);
            this.Controls.Add(this.btnRemoverAtu);
            this.Controls.Add(this.txtDtRendAtu);
            this.Controls.Add(this.label33);
            this.Controls.Add(this.btnIncluirAtu);
            this.Controls.Add(this.txtCifraoAtu);
            this.Controls.Add(this.lblValorBruto);
            this.Controls.Add(this.txtValorBruto);
            this.Controls.Add(this.txtCifraoBru);
            this.Controls.Add(this.lblRendBruto);
            this.Controls.Add(this.txtVlrRendBru);
            this.Controls.Add(this.lblRendLiq);
            this.Controls.Add(this.txtVlrRendLiq);
            this.Controls.Add(this.txtCifraoLiq);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.btnSair);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMovInvestimento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Informes de Investimentos";
            this.pnlGridMovInv.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel pnlGridMovInv;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGrid;
        internal System.Windows.Forms.Button btnSair;
        internal System.Windows.Forms.Label label26;
        internal System.Windows.Forms.TextBox txtIdMov;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox txtuserlanc;
        internal System.Windows.Forms.TextBox txtuseralt;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.MaskedTextBox txtdataalt;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        private System.Windows.Forms.Button btnRemoverAtu;
        internal System.Windows.Forms.DateTimePicker txtDtRendAtu;
        internal System.Windows.Forms.Label label33;
        private System.Windows.Forms.Button btnIncluirAtu;
        internal System.Windows.Forms.TextBox txtCifraoAtu;
        internal System.Windows.Forms.Label lblValorBruto;
        internal System.Windows.Forms.TextBox txtValorBruto;
        internal System.Windows.Forms.TextBox txtCifraoBru;
        internal System.Windows.Forms.Label lblRendBruto;
        internal System.Windows.Forms.TextBox txtVlrRendBru;
        internal System.Windows.Forms.Label lblRendLiq;
        internal System.Windows.Forms.TextBox txtVlrRendLiq;
        internal System.Windows.Forms.TextBox txtCifraoLiq;
        internal System.Windows.Forms.TextBox txtCifraoVlrLiq;
        internal System.Windows.Forms.Label lblValorLiquido;
        internal System.Windows.Forms.TextBox txtValorLiquido;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.TextBox txtValorIni;
        internal System.Windows.Forms.TextBox txtCifraoIni;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label lblMovtoIni;
    }
}
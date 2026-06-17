namespace F_Aplicacao
{
    partial class frmCategoriaCadastrar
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbEmprPad = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtIdVinculo = new System.Windows.Forms.TextBox();
            this.lblNumRecor = new System.Windows.Forms.Label();
            this.lblIdRecor = new System.Windows.Forms.Label();
            this.chkFatura = new System.Windows.Forms.CheckBox();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.lblRecor = new System.Windows.Forms.Label();
            this.txtQtdeRecor = new System.Windows.Forms.TextBox();
            this.txtDataMetaCat = new System.Windows.Forms.TextBox();
            this.btnRemover = new System.Windows.Forms.Button();
            this.btnIncluirMeta = new System.Windows.Forms.Button();
            this.lblDataMetaCat = new System.Windows.Forms.Label();
            this.lblMetaCat = new System.Windows.Forms.Label();
            this.txtMetaCat = new System.Windows.Forms.TextBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGravar = new System.Windows.Forms.Button();
            this.chkTodos = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridMeta = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMeta)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 80);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Descrição";
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCodigo.Location = new System.Drawing.Point(8, 46);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(4);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.ReadOnly = true;
            this.txtCodigo.Size = new System.Drawing.Size(90, 26);
            this.txtCodigo.TabIndex = 0;
            this.txtCodigo.TabStop = false;
            this.txtCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(8, 102);
            this.txtDescricao.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(518, 26);
            this.txtDescricao.TabIndex = 4;
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.BackColor = System.Drawing.Color.White;
            this.txtdatalanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdatalanc.Location = new System.Drawing.Point(365, 258);
            this.txtdatalanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.ReadOnly = true;
            this.txtdatalanc.Size = new System.Drawing.Size(164, 26);
            this.txtdatalanc.TabIndex = 99;
            this.txtdatalanc.TabStop = false;
            // 
            // Label6
            // 
            this.Label6.Location = new System.Drawing.Point(362, 236);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(171, 18);
            this.Label6.TabIndex = 10;
            this.Label6.Text = "Data / Hora Lançamento";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtuseralt
            // 
            this.txtuseralt.BackColor = System.Drawing.Color.White;
            this.txtuseralt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuseralt.Location = new System.Drawing.Point(9, 315);
            this.txtuseralt.Margin = new System.Windows.Forms.Padding(4);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.ReadOnly = true;
            this.txtuseralt.Size = new System.Drawing.Size(148, 26);
            this.txtuseralt.TabIndex = 99;
            this.txtuseralt.TabStop = false;
            this.txtuseralt.Text = "1";
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(362, 292);
            this.Label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(164, 18);
            this.Label9.TabIndex = 11;
            this.Label9.Text = "Data / Hora Alteração";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label13
            // 
            this.Label13.Location = new System.Drawing.Point(6, 293);
            this.Label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(151, 18);
            this.Label13.TabIndex = 5;
            this.Label13.Text = "Usuário Alteração";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtdataalt
            // 
            this.txtdataalt.BackColor = System.Drawing.Color.White;
            this.txtdataalt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdataalt.Location = new System.Drawing.Point(365, 314);
            this.txtdataalt.Margin = new System.Windows.Forms.Padding(4);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.ReadOnly = true;
            this.txtdataalt.Size = new System.Drawing.Size(164, 26);
            this.txtdataalt.TabIndex = 9;
            this.txtdataalt.TabStop = false;
            this.txtdataalt.Tag = "AtualizarGrid";
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.BackColor = System.Drawing.Color.White;
            this.txtuserlanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuserlanc.Location = new System.Drawing.Point(9, 258);
            this.txtuserlanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.ReadOnly = true;
            this.txtuserlanc.Size = new System.Drawing.Size(152, 26);
            this.txtuserlanc.TabIndex = 99;
            this.txtuserlanc.TabStop = false;
            this.txtuserlanc.Text = "1";
            // 
            // Label4
            // 
            this.Label4.Location = new System.Drawing.Point(6, 236);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(151, 18);
            this.Label4.TabIndex = 8;
            this.Label4.Text = "Usuário Lançamento";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmbEmprPad);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtIdVinculo);
            this.groupBox1.Controls.Add(this.lblNumRecor);
            this.groupBox1.Controls.Add(this.lblIdRecor);
            this.groupBox1.Controls.Add(this.chkFatura);
            this.groupBox1.Controls.Add(this.chkAtivo);
            this.groupBox1.Controls.Add(this.Label13);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtdatalanc);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.Label6);
            this.groupBox1.Controls.Add(this.txtCodigo);
            this.groupBox1.Controls.Add(this.txtuseralt);
            this.groupBox1.Controls.Add(this.txtDescricao);
            this.groupBox1.Controls.Add(this.Label9);
            this.groupBox1.Controls.Add(this.Label4);
            this.groupBox1.Controls.Add(this.txtuserlanc);
            this.groupBox1.Controls.Add(this.txtdataalt);
            this.groupBox1.Location = new System.Drawing.Point(13, 14);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(538, 140);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dados";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(110, 25);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 18);
            this.label8.TabIndex = 109;
            this.label8.Text = "Empresa ";
            // 
            // cmbEmprPad
            // 
            this.cmbEmprPad.BackColor = System.Drawing.Color.White;
            this.cmbEmprPad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmprPad.FormattingEnabled = true;
            this.cmbEmprPad.Items.AddRange(new object[] {
            "Administrador",
            "Master",
            "Padrão"});
            this.cmbEmprPad.Location = new System.Drawing.Point(105, 46);
            this.cmbEmprPad.Name = "cmbEmprPad";
            this.cmbEmprPad.Size = new System.Drawing.Size(125, 26);
            this.cmbEmprPad.TabIndex = 1;
            this.cmbEmprPad.SelectedIndexChanged += new System.EventHandler(this.cmbEmprPad_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(234, 24);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 18);
            this.label5.TabIndex = 107;
            this.label5.Text = "Id Vinculo";
            this.label5.Visible = false;
            // 
            // txtIdVinculo
            // 
            this.txtIdVinculo.BackColor = System.Drawing.Color.White;
            this.txtIdVinculo.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtIdVinculo.Enabled = false;
            this.txtIdVinculo.Location = new System.Drawing.Point(237, 46);
            this.txtIdVinculo.Margin = new System.Windows.Forms.Padding(4);
            this.txtIdVinculo.Name = "txtIdVinculo";
            this.txtIdVinculo.Size = new System.Drawing.Size(67, 26);
            this.txtIdVinculo.TabIndex = 106;
            this.txtIdVinculo.TabStop = false;
            this.txtIdVinculo.Visible = false;
            // 
            // lblNumRecor
            // 
            this.lblNumRecor.Location = new System.Drawing.Point(502, 16);
            this.lblNumRecor.Name = "lblNumRecor";
            this.lblNumRecor.Size = new System.Drawing.Size(32, 21);
            this.lblNumRecor.TabIndex = 105;
            this.lblNumRecor.Text = "0";
            this.lblNumRecor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIdRecor
            // 
            this.lblIdRecor.Location = new System.Drawing.Point(391, 16);
            this.lblIdRecor.Name = "lblIdRecor";
            this.lblIdRecor.Size = new System.Drawing.Size(105, 21);
            this.lblIdRecor.TabIndex = 104;
            this.lblIdRecor.Text = " Recor.  Meta:";
            this.lblIdRecor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkFatura
            // 
            this.chkFatura.AutoSize = true;
            this.chkFatura.Location = new System.Drawing.Point(343, 46);
            this.chkFatura.Name = "chkFatura";
            this.chkFatura.Size = new System.Drawing.Size(117, 22);
            this.chkFatura.TabIndex = 2;
            this.chkFatura.Text = "Fatura Cartão";
            this.chkFatura.UseVisualStyleBackColor = true;
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(470, 46);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(59, 22);
            this.chkAtivo.TabIndex = 3;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // lblRecor
            // 
            this.lblRecor.Location = new System.Drawing.Point(286, 22);
            this.lblRecor.Name = "lblRecor";
            this.lblRecor.Size = new System.Drawing.Size(128, 21);
            this.lblRecor.TabIndex = 102;
            this.lblRecor.Text = "Qtde. Recor.";
            this.lblRecor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtQtdeRecor
            // 
            this.txtQtdeRecor.Enabled = false;
            this.txtQtdeRecor.Location = new System.Drawing.Point(285, 47);
            this.txtQtdeRecor.Name = "txtQtdeRecor";
            this.txtQtdeRecor.Size = new System.Drawing.Size(96, 26);
            this.txtQtdeRecor.TabIndex = 7;
            // 
            // txtDataMetaCat
            // 
            this.txtDataMetaCat.Enabled = false;
            this.txtDataMetaCat.Location = new System.Drawing.Point(155, 47);
            this.txtDataMetaCat.Name = "txtDataMetaCat";
            this.txtDataMetaCat.Size = new System.Drawing.Size(121, 26);
            this.txtDataMetaCat.TabIndex = 6;
            this.toolTip1.SetToolTip(this.txtDataMetaCat, "Data Início Meta");
            this.txtDataMetaCat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataMetaCat_KeyPress);
            this.txtDataMetaCat.Leave += new System.EventHandler(this.txtDataMetaCat_Leave);
            // 
            // btnRemover
            // 
            this.btnRemover.BackgroundImage = global::F_Aplicacao.Properties.Resources.Exclusao;
            this.btnRemover.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRemover.Enabled = false;
            this.btnRemover.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemover.Location = new System.Drawing.Point(425, 48);
            this.btnRemover.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemover.Name = "btnRemover";
            this.btnRemover.Size = new System.Drawing.Size(29, 26);
            this.btnRemover.TabIndex = 9;
            this.toolTip1.SetToolTip(this.btnRemover, "Remover Meta");
            this.btnRemover.UseVisualStyleBackColor = true;
            this.btnRemover.Click += new System.EventHandler(this.btnRemover_Click);
            // 
            // btnIncluirMeta
            // 
            this.btnIncluirMeta.Enabled = false;
            this.btnIncluirMeta.Image = global::F_Aplicacao.Properties.Resources.Incluir;
            this.btnIncluirMeta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIncluirMeta.Location = new System.Drawing.Point(388, 48);
            this.btnIncluirMeta.Margin = new System.Windows.Forms.Padding(4);
            this.btnIncluirMeta.Name = "btnIncluirMeta";
            this.btnIncluirMeta.Size = new System.Drawing.Size(29, 26);
            this.btnIncluirMeta.TabIndex = 8;
            this.toolTip1.SetToolTip(this.btnIncluirMeta, "F1 - Gravar");
            this.btnIncluirMeta.UseVisualStyleBackColor = true;
            this.btnIncluirMeta.Click += new System.EventHandler(this.btnIncluirMeta_Click);
            // 
            // lblDataMetaCat
            // 
            this.lblDataMetaCat.Location = new System.Drawing.Point(158, 25);
            this.lblDataMetaCat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDataMetaCat.Name = "lblDataMetaCat";
            this.lblDataMetaCat.Size = new System.Drawing.Size(118, 18);
            this.lblDataMetaCat.TabIndex = 17;
            this.lblDataMetaCat.Text = "Data Início Meta";
            this.lblDataMetaCat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMetaCat
            // 
            this.lblMetaCat.Location = new System.Drawing.Point(4, 25);
            this.lblMetaCat.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMetaCat.Name = "lblMetaCat";
            this.lblMetaCat.Size = new System.Drawing.Size(151, 18);
            this.lblMetaCat.TabIndex = 15;
            this.lblMetaCat.Text = "Meta (R$)";
            this.lblMetaCat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMetaCat
            // 
            this.txtMetaCat.BackColor = System.Drawing.Color.White;
            this.txtMetaCat.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.txtMetaCat.Enabled = false;
            this.txtMetaCat.Location = new System.Drawing.Point(7, 47);
            this.txtMetaCat.Margin = new System.Windows.Forms.Padding(4);
            this.txtMetaCat.Name = "txtMetaCat";
            this.txtMetaCat.Size = new System.Drawing.Size(141, 26);
            this.txtMetaCat.TabIndex = 5;
            this.txtMetaCat.TextChanged += new System.EventHandler(this.txtMetaCat_TextChanged);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::F_Aplicacao.Properties.Resources.Cancelado;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(435, 554);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(116, 37);
            this.btnCancelar.TabIndex = 11;
            this.btnCancelar.Text = "      &Cancelar";
            this.toolTip1.SetToolTip(this.btnCancelar, "F8 - Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGravar
            // 
            this.btnGravar.Image = global::F_Aplicacao.Properties.Resources.Gravar;
            this.btnGravar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.Location = new System.Drawing.Point(311, 554);
            this.btnGravar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(116, 37);
            this.btnGravar.TabIndex = 10;
            this.btnGravar.Text = "       &Gravar";
            this.toolTip1.SetToolTip(this.btnGravar, "F1 - Gravar");
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
            // 
            // chkTodos
            // 
            this.chkTodos.AutoSize = true;
            this.chkTodos.Location = new System.Drawing.Point(461, 53);
            this.chkTodos.Name = "chkTodos";
            this.chkTodos.Size = new System.Drawing.Size(68, 22);
            this.chkTodos.TabIndex = 10;
            this.chkTodos.Text = "Todos";
            this.toolTip1.SetToolTip(this.chkTodos, "Carregar todas as mês e não somente do ano vigente");
            this.chkTodos.UseVisualStyleBackColor = true;
            this.chkTodos.CheckedChanged += new System.EventHandler(this.chkTodos_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.chkTodos);
            this.groupBox2.Controls.Add(this.txtMetaCat);
            this.groupBox2.Controls.Add(this.lblRecor);
            this.groupBox2.Controls.Add(this.lblMetaCat);
            this.groupBox2.Controls.Add(this.txtQtdeRecor);
            this.groupBox2.Controls.Add(this.lblDataMetaCat);
            this.groupBox2.Controls.Add(this.txtDataMetaCat);
            this.groupBox2.Controls.Add(this.btnIncluirMeta);
            this.groupBox2.Controls.Add(this.btnRemover);
            this.groupBox2.Location = new System.Drawing.Point(14, 161);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(537, 386);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Meta";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridMeta);
            this.panel1.Location = new System.Drawing.Point(7, 89);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(522, 285);
            this.panel1.TabIndex = 103;
            // 
            // dataGridMeta
            // 
            this.dataGridMeta.AllowUserToAddRows = false;
            this.dataGridMeta.AllowUserToDeleteRows = false;
            this.dataGridMeta.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dataGridMeta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridMeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridMeta.Location = new System.Drawing.Point(0, 0);
            this.dataGridMeta.MultiSelect = false;
            this.dataGridMeta.Name = "dataGridMeta";
            this.dataGridMeta.ReadOnly = true;
            this.dataGridMeta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridMeta.Size = new System.Drawing.Size(522, 285);
            this.dataGridMeta.TabIndex = 10;
            this.dataGridMeta.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridMeta_CellDoubleClick_1);
            // 
            // frmCategoriaCadastrar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(564, 600);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGravar);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmCategoriaCadastrar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Categoria";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCategoriaCadastrar_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridMeta)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtDescricao;
        private System.Windows.Forms.Button btnGravar;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtuseralt;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.MaskedTextBox txtdataalt;
        internal System.Windows.Forms.TextBox txtuserlanc;
        internal System.Windows.Forms.Label Label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.Button btnIncluirMeta;
        internal System.Windows.Forms.Label lblDataMetaCat;
        internal System.Windows.Forms.Label lblMetaCat;
        internal System.Windows.Forms.TextBox txtMetaCat;
        private System.Windows.Forms.Button btnRemover;
        private System.Windows.Forms.TextBox txtDataMetaCat;
        private System.Windows.Forms.CheckBox chkFatura;
        internal System.Windows.Forms.Label lblRecor;
        internal System.Windows.Forms.TextBox txtQtdeRecor;
        internal System.Windows.Forms.Label lblIdRecor;
        private System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox txtIdVinculo;
        internal System.Windows.Forms.Label lblNumRecor;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbEmprPad;
        private System.Windows.Forms.CheckBox chkTodos;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridMeta;
    }
}
namespace F_Aplicacao.Forms.Forms_Consultas
{
    partial class frmSelecionarObjInv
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnSelecionar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnnovo = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnCosultar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTotalObj = new System.Windows.Forms.TextBox();
            this.txtTotalInv = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbEmprPad = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(600, 41);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(118, 22);
            this.chkAtivo.TabIndex = 36;
            this.chkAtivo.Text = "Listar Inativos";
            this.chkAtivo.UseVisualStyleBackColor = true;
            this.chkAtivo.CheckedChanged += new System.EventHandler(this.chkAtivo_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnImprimir);
            this.groupBox1.Controls.Add(this.btnSelecionar);
            this.groupBox1.Controls.Add(this.btnSair);
            this.groupBox1.Controls.Add(this.btnnovo);
            this.groupBox1.Controls.Add(this.btnAlterar);
            this.groupBox1.Controls.Add(this.btnCosultar);
            this.groupBox1.Controls.Add(this.btnExcluir);
            this.groupBox1.Location = new System.Drawing.Point(12, 398);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(828, 67);
            this.groupBox1.TabIndex = 35;
            this.groupBox1.TabStop = false;
            // 
            // btnImprimir
            // 
            this.btnImprimir.AccessibleDescription = "";
            this.btnImprimir.AccessibleName = "";
            this.btnImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnImprimir.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnImprimir.Image = global::F_Aplicacao.Properties.Resources.Imprimir;
            this.btnImprimir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimir.Location = new System.Drawing.Point(540, 20);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(4);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(116, 37);
            this.btnImprimir.TabIndex = 11;
            this.btnImprimir.Tag = "";
            this.btnImprimir.Text = "      &Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnSelecionar
            // 
            this.btnSelecionar.AccessibleDescription = "";
            this.btnSelecionar.AccessibleName = "";
            this.btnSelecionar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnSelecionar.Image = global::F_Aplicacao.Properties.Resources.Selecionar;
            this.btnSelecionar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelecionar.Location = new System.Drawing.Point(540, 20);
            this.btnSelecionar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelecionar.Name = "btnSelecionar";
            this.btnSelecionar.Size = new System.Drawing.Size(116, 37);
            this.btnSelecionar.TabIndex = 6;
            this.btnSelecionar.Tag = "";
            this.btnSelecionar.Text = "      S&elecionar";
            this.btnSelecionar.UseVisualStyleBackColor = true;
            this.btnSelecionar.Click += new System.EventHandler(this.btnSelecionar_Click);
            // 
            // btnSair
            // 
            this.btnSair.AccessibleDescription = "";
            this.btnSair.AccessibleName = "";
            this.btnSair.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSair.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnSair.Image = global::F_Aplicacao.Properties.Resources.Sair;
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSair.Location = new System.Drawing.Point(664, 20);
            this.btnSair.Margin = new System.Windows.Forms.Padding(4);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(116, 37);
            this.btnSair.TabIndex = 10;
            this.btnSair.Tag = "";
            this.btnSair.Text = "     &Sair";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnnovo
            // 
            this.btnnovo.AccessibleDescription = "";
            this.btnnovo.AccessibleName = "";
            this.btnnovo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnnovo.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnnovo.Image = global::F_Aplicacao.Properties.Resources.Novo;
            this.btnnovo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnnovo.Location = new System.Drawing.Point(44, 20);
            this.btnnovo.Margin = new System.Windows.Forms.Padding(4);
            this.btnnovo.Name = "btnnovo";
            this.btnnovo.Size = new System.Drawing.Size(116, 37);
            this.btnnovo.TabIndex = 0;
            this.btnnovo.Tag = "";
            this.btnnovo.Text = "    &Inserir";
            this.btnnovo.UseVisualStyleBackColor = true;
            this.btnnovo.Click += new System.EventHandler(this.btnnovo_Click);
            // 
            // btnAlterar
            // 
            this.btnAlterar.AccessibleDescription = "";
            this.btnAlterar.AccessibleName = "";
            this.btnAlterar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAlterar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnAlterar.Image = global::F_Aplicacao.Properties.Resources.Alterar;
            this.btnAlterar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlterar.Location = new System.Drawing.Point(168, 20);
            this.btnAlterar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(116, 37);
            this.btnAlterar.TabIndex = 9;
            this.btnAlterar.Tag = "";
            this.btnAlterar.Text = "  &Alterar";
            this.btnAlterar.UseVisualStyleBackColor = true;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click);
            // 
            // btnCosultar
            // 
            this.btnCosultar.AccessibleDescription = "";
            this.btnCosultar.AccessibleName = "";
            this.btnCosultar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCosultar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnCosultar.Image = global::F_Aplicacao.Properties.Resources.Pesquisa;
            this.btnCosultar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCosultar.Location = new System.Drawing.Point(416, 20);
            this.btnCosultar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCosultar.Name = "btnCosultar";
            this.btnCosultar.Size = new System.Drawing.Size(116, 37);
            this.btnCosultar.TabIndex = 7;
            this.btnCosultar.Tag = "";
            this.btnCosultar.Text = "     &Consultar";
            this.btnCosultar.UseVisualStyleBackColor = true;
            this.btnCosultar.Click += new System.EventHandler(this.btnCosultar_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.AccessibleDescription = "";
            this.btnExcluir.AccessibleName = "";
            this.btnExcluir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExcluir.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnExcluir.Image = global::F_Aplicacao.Properties.Resources.Exclusao;
            this.btnExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExcluir.Location = new System.Drawing.Point(292, 20);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(116, 37);
            this.btnExcluir.TabIndex = 8;
            this.btnExcluir.Tag = "";
            this.btnExcluir.Text = "  &Excluir";
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            this.dataGrid.AllowUserToOrderColumns = true;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Gainsboro;
            this.dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(12, 71);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersVisible = false;
            this.dataGrid.RowHeadersWidth = 20;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(828, 276);
            this.dataGrid.TabIndex = 34;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Enabled = false;
            this.btnPesquisar.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisar.Location = new System.Drawing.Point(724, 28);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(116, 37);
            this.btnPesquisar.TabIndex = 33;
            this.btnPesquisar.Text = "       &Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Visible = false;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // txtPesquisar
            // 
            this.txtPesquisar.Location = new System.Drawing.Point(143, 39);
            this.txtPesquisar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(451, 26);
            this.txtPesquisar.TabIndex = 32;
            this.txtPesquisar.TextChanged += new System.EventHandler(this.txtPesquisar_TextChanged);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(140, 14);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 20);
            this.label5.TabIndex = 31;
            this.label5.Text = "Código | Descrição";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 350);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 18);
            this.label1.TabIndex = 37;
            this.label1.Text = "Total Objetivos";
            // 
            // txtTotalObj
            // 
            this.txtTotalObj.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtTotalObj.Location = new System.Drawing.Point(15, 372);
            this.txtTotalObj.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTotalObj.Name = "txtTotalObj";
            this.txtTotalObj.ReadOnly = true;
            this.txtTotalObj.Size = new System.Drawing.Size(146, 26);
            this.txtTotalObj.TabIndex = 38;
            this.txtTotalObj.TabStop = false;
            // 
            // txtTotalInv
            // 
            this.txtTotalInv.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtTotalInv.Location = new System.Drawing.Point(694, 372);
            this.txtTotalInv.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtTotalInv.Name = "txtTotalInv";
            this.txtTotalInv.ReadOnly = true;
            this.txtTotalInv.Size = new System.Drawing.Size(146, 26);
            this.txtTotalInv.TabIndex = 225;
            this.txtTotalInv.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(691, 350);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 18);
            this.label2.TabIndex = 224;
            this.label2.Text = "Total Investido";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 14);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 18);
            this.label8.TabIndex = 227;
            this.label8.Text = "Empresa ";
            // 
            // cmbEmprPad
            // 
            this.cmbEmprPad.BackColor = System.Drawing.Color.White;
            this.cmbEmprPad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEmprPad.FormattingEnabled = true;
            this.cmbEmprPad.Location = new System.Drawing.Point(12, 39);
            this.cmbEmprPad.Name = "cmbEmprPad";
            this.cmbEmprPad.Size = new System.Drawing.Size(125, 26);
            this.cmbEmprPad.TabIndex = 226;
            this.cmbEmprPad.SelectedIndexChanged += new System.EventHandler(this.cmbEmprPad_SelectedIndexChanged);
            // 
            // frmSelecionarObjInv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(852, 475);
            this.ControlBox = false;
            this.Controls.Add(this.label8);
            this.Controls.Add(this.cmbEmprPad);
            this.Controls.Add(this.txtTotalInv);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTotalObj);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkAtivo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisar);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSelecionarObjInv";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Objetivo Investimento";
            this.Load += new System.EventHandler(this.frmSelecionarObjInv_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSelecionarObjInv_KeyDown);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.Button btnImprimir;
        internal System.Windows.Forms.Button btnSelecionar;
        internal System.Windows.Forms.Button btnSair;
        internal System.Windows.Forms.Button btnnovo;
        internal System.Windows.Forms.Button btnAlterar;
        internal System.Windows.Forms.Button btnCosultar;
        internal System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.DataGridView dataGrid;
        private System.Windows.Forms.Button btnPesquisar;
        internal System.Windows.Forms.TextBox txtPesquisar;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        internal System.Windows.Forms.TextBox txtTotalObj;
        internal System.Windows.Forms.TextBox txtTotalInv;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbEmprPad;
    }
}
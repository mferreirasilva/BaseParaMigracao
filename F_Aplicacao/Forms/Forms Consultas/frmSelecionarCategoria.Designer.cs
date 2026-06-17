namespace F_Aplicacao
{
    partial class FrmSelecionarCategoria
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label5 = new System.Windows.Forms.Label();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnSelecionar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnnovo = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnCosultar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(9, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Código | Descrição:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPesquisar
            // 
            this.txtPesquisar.Location = new System.Drawing.Point(149, 22);
            this.txtPesquisar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(332, 26);
            this.txtPesquisar.TabIndex = 1;
            this.txtPesquisar.TextChanged += new System.EventHandler(this.txtPesquisar_TextChanged);
            this.txtPesquisar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPesquisar_KeyPress);
            // 
            // btnImprimir
            // 
            this.btnImprimir.AccessibleDescription = "";
            this.btnImprimir.AccessibleName = "";
            this.btnImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnImprimir.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnImprimir.Image = global::F_Aplicacao.Properties.Resources.Imprimir;
            this.btnImprimir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimir.Location = new System.Drawing.Point(505, 20);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(4);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(116, 37);
            this.btnImprimir.TabIndex = 11;
            this.btnImprimir.Tag = "";
            this.btnImprimir.Text = "      &Imprimir";
            this.toolTip1.SetToolTip(this.btnImprimir, "F6 - Imprimir");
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
            this.btnSelecionar.Location = new System.Drawing.Point(505, 20);
            this.btnSelecionar.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelecionar.Name = "btnSelecionar";
            this.btnSelecionar.Size = new System.Drawing.Size(116, 37);
            this.btnSelecionar.TabIndex = 6;
            this.btnSelecionar.Tag = "";
            this.btnSelecionar.Text = "      S&elecionar";
            this.toolTip1.SetToolTip(this.btnSelecionar, "F2 - Novo");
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
            this.btnSair.Location = new System.Drawing.Point(629, 20);
            this.btnSair.Margin = new System.Windows.Forms.Padding(4);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(116, 37);
            this.btnSair.TabIndex = 10;
            this.btnSair.Tag = "";
            this.btnSair.Text = "     &Sair";
            this.toolTip1.SetToolTip(this.btnSair, "ESC - Sair");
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
            this.btnnovo.Location = new System.Drawing.Point(9, 20);
            this.btnnovo.Margin = new System.Windows.Forms.Padding(4);
            this.btnnovo.Name = "btnnovo";
            this.btnnovo.Size = new System.Drawing.Size(116, 37);
            this.btnnovo.TabIndex = 0;
            this.btnnovo.Tag = "";
            this.btnnovo.Text = "    &Inserir";
            this.toolTip1.SetToolTip(this.btnnovo, "F2 - Inserir");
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
            this.btnAlterar.Location = new System.Drawing.Point(133, 20);
            this.btnAlterar.Margin = new System.Windows.Forms.Padding(4);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(116, 37);
            this.btnAlterar.TabIndex = 9;
            this.btnAlterar.Tag = "";
            this.btnAlterar.Text = "  &Alterar";
            this.toolTip1.SetToolTip(this.btnAlterar, "F3 - Alterar");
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
            this.btnCosultar.Location = new System.Drawing.Point(381, 20);
            this.btnCosultar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCosultar.Name = "btnCosultar";
            this.btnCosultar.Size = new System.Drawing.Size(116, 37);
            this.btnCosultar.TabIndex = 7;
            this.btnCosultar.Tag = "";
            this.btnCosultar.Text = "     &Consultar";
            this.toolTip1.SetToolTip(this.btnCosultar, "F5 - Consultar");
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
            this.btnExcluir.Location = new System.Drawing.Point(257, 20);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(116, 37);
            this.btnExcluir.TabIndex = 8;
            this.btnExcluir.Tag = "";
            this.btnExcluir.Text = "  &Excluir";
            this.toolTip1.SetToolTip(this.btnExcluir, "F4 - Excluir");
            this.btnExcluir.UseVisualStyleBackColor = true;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Enabled = false;
            this.btnPesquisar.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisar.Location = new System.Drawing.Point(655, 16);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(116, 37);
            this.btnPesquisar.TabIndex = 2;
            this.btnPesquisar.Text = "       &Pesquisar";
            this.toolTip1.SetToolTip(this.btnPesquisar, "F7 - Pesquisar");
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Visible = false;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            this.dataGrid.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            this.dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(12, 59);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersVisible = false;
            this.dataGrid.RowHeadersWidth = 20;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(756, 263);
            this.dataGrid.TabIndex = 5;
            this.dataGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGrid_CellDoubleClick);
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
            this.groupBox1.Location = new System.Drawing.Point(12, 328);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(756, 67);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(487, 24);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(118, 22);
            this.chkAtivo.TabIndex = 18;
            this.chkAtivo.Text = "Listar Inativos";
            this.chkAtivo.UseVisualStyleBackColor = true;
            this.chkAtivo.CheckedChanged += new System.EventHandler(this.chkAtivo_CheckedChanged);
            // 
            // frmSelecionarCategoria
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(780, 410);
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
            this.MaximizeBox = false;
            this.Name = "frmSelecionarCategoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Categoria";
            this.Load += new System.EventHandler(this.frmSelecionarCategoria_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmSelecionarCategoria_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btnnovo;
        internal System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox txtPesquisar;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.DataGridView dataGrid;
        internal System.Windows.Forms.Button btnSelecionar;
        internal System.Windows.Forms.Button btnCosultar;
        internal System.Windows.Forms.Button btnExcluir;
        internal System.Windows.Forms.Button btnAlterar;
        internal System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.CheckBox chkAtivo;
    }
}
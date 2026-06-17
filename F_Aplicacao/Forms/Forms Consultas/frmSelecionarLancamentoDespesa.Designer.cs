namespace F_Aplicacao
{
    partial class frmSelecionarLancamentoDespesa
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSelecionarLancamentoDespesa));
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnSelecionar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnnovo = new System.Windows.Forms.Button();
            this.btnAlterar = new System.Windows.Forms.Button();
            this.btnCosultar = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.txtPesquisar = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chkListarTodos = new System.Windows.Forms.CheckBox();
            this.btnReplicar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // btnImprimir
            // 
            this.btnImprimir.AccessibleDescription = "";
            this.btnImprimir.AccessibleName = "";
            this.btnImprimir.BackColor = System.Drawing.SystemColors.Control;
            this.btnImprimir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnImprimir.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnImprimir.Image = global::F_Aplicacao.Properties.Resources.Imprimir;
            this.btnImprimir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImprimir.Location = new System.Drawing.Point(677, 13);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(117, 40);
            this.btnImprimir.TabIndex = 11;
            this.btnImprimir.Tag = "";
            this.btnImprimir.Text = "        &Imprimir";
            this.toolTip1.SetToolTip(this.btnImprimir, "F6 - Imprimir");
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnSelecionar
            // 
            this.btnSelecionar.AccessibleDescription = "";
            this.btnSelecionar.AccessibleName = "";
            this.btnSelecionar.BackColor = System.Drawing.Color.Gainsboro;
            this.btnSelecionar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnSelecionar.Image = global::F_Aplicacao.Properties.Resources.Selecionar;
            this.btnSelecionar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelecionar.Location = new System.Drawing.Point(678, 13);
            this.btnSelecionar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSelecionar.Name = "btnSelecionar";
            this.btnSelecionar.Size = new System.Drawing.Size(117, 40);
            this.btnSelecionar.TabIndex = 6;
            this.btnSelecionar.Tag = "";
            this.btnSelecionar.Text = "      S&elecionar";
            this.toolTip1.SetToolTip(this.btnSelecionar, "F2 - Novo");
            this.btnSelecionar.UseVisualStyleBackColor = false;
            this.btnSelecionar.Click += new System.EventHandler(this.btnSelecionar_Click);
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
            this.btnSair.Location = new System.Drawing.Point(804, 13);
            this.btnSair.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(117, 40);
            this.btnSair.TabIndex = 10;
            this.btnSair.Tag = "";
            this.btnSair.Text = "     &Sair";
            this.toolTip1.SetToolTip(this.btnSair, "ESC - Sair");
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnnovo
            // 
            this.btnnovo.AccessibleDescription = "";
            this.btnnovo.AccessibleName = "";
            this.btnnovo.BackColor = System.Drawing.SystemColors.Control;
            this.btnnovo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnnovo.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnnovo.Image = global::F_Aplicacao.Properties.Resources.Novo;
            this.btnnovo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnnovo.Location = new System.Drawing.Point(42, 13);
            this.btnnovo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnnovo.Name = "btnnovo";
            this.btnnovo.Size = new System.Drawing.Size(117, 40);
            this.btnnovo.TabIndex = 0;
            this.btnnovo.Tag = "";
            this.btnnovo.Text = "      &Inserir";
            this.toolTip1.SetToolTip(this.btnnovo, "F2 - Inserir");
            this.btnnovo.UseVisualStyleBackColor = false;
            this.btnnovo.Click += new System.EventHandler(this.btnnovo_Click);
            // 
            // btnAlterar
            // 
            this.btnAlterar.AccessibleDescription = "";
            this.btnAlterar.AccessibleName = "";
            this.btnAlterar.BackColor = System.Drawing.SystemColors.Control;
            this.btnAlterar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAlterar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnAlterar.Image = global::F_Aplicacao.Properties.Resources.Alterar;
            this.btnAlterar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAlterar.Location = new System.Drawing.Point(169, 13);
            this.btnAlterar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(117, 40);
            this.btnAlterar.TabIndex = 9;
            this.btnAlterar.Tag = "";
            this.btnAlterar.Text = "  &Alterar";
            this.toolTip1.SetToolTip(this.btnAlterar, "F3 - Alterar");
            this.btnAlterar.UseVisualStyleBackColor = false;
            this.btnAlterar.Click += new System.EventHandler(this.btnAlterar_Click);
            // 
            // btnCosultar
            // 
            this.btnCosultar.AccessibleDescription = "";
            this.btnCosultar.AccessibleName = "";
            this.btnCosultar.BackColor = System.Drawing.SystemColors.Control;
            this.btnCosultar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCosultar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnCosultar.Image = global::F_Aplicacao.Properties.Resources.Pesquisa;
            this.btnCosultar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCosultar.Location = new System.Drawing.Point(423, 13);
            this.btnCosultar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnCosultar.Name = "btnCosultar";
            this.btnCosultar.Size = new System.Drawing.Size(117, 40);
            this.btnCosultar.TabIndex = 7;
            this.btnCosultar.Tag = "";
            this.btnCosultar.Text = "        &Consultar";
            this.toolTip1.SetToolTip(this.btnCosultar, "F5 - Consultar");
            this.btnCosultar.UseVisualStyleBackColor = false;
            this.btnCosultar.Click += new System.EventHandler(this.btnCosultar_Click);
            // 
            // btnExcluir
            // 
            this.btnExcluir.AccessibleDescription = "";
            this.btnExcluir.AccessibleName = "";
            this.btnExcluir.BackColor = System.Drawing.SystemColors.Control;
            this.btnExcluir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnExcluir.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnExcluir.Image = global::F_Aplicacao.Properties.Resources.Exclusao;
            this.btnExcluir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExcluir.Location = new System.Drawing.Point(296, 13);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(117, 40);
            this.btnExcluir.TabIndex = 8;
            this.btnExcluir.Tag = "";
            this.btnExcluir.Text = "   &Excluir";
            this.toolTip1.SetToolTip(this.btnExcluir, "F4 - Excluir");
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisar.Location = new System.Drawing.Point(856, 14);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(117, 33);
            this.btnPesquisar.TabIndex = 14;
            this.btnPesquisar.Text = "       &Pesquisar";
            this.toolTip1.SetToolTip(this.btnPesquisar, "F7 - Pesquisar");
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnReplicar);
            this.groupBox1.Controls.Add(this.btnImprimir);
            this.groupBox1.Controls.Add(this.btnSelecionar);
            this.groupBox1.Controls.Add(this.btnSair);
            this.groupBox1.Controls.Add(this.btnnovo);
            this.groupBox1.Controls.Add(this.btnAlterar);
            this.groupBox1.Controls.Add(this.btnCosultar);
            this.groupBox1.Controls.Add(this.btnExcluir);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(14, 524);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(960, 60);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            this.dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(11, 52);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersVisible = false;
            this.dataGrid.RowHeadersWidth = 20;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(962, 466);
            this.dataGrid.TabIndex = 15;
            this.dataGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGrid_CellContentClick);
            this.dataGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGrid_CellDoubleClick);
            // 
            // txtPesquisar
            // 
            this.txtPesquisar.Location = new System.Drawing.Point(211, 19);
            this.txtPesquisar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Size = new System.Drawing.Size(516, 22);
            this.txtPesquisar.TabIndex = 13;
            this.txtPesquisar.TextChanged += new System.EventHandler(this.txtPesquisar_TextChanged);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(9, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(196, 18);
            this.label5.TabIndex = 12;
            this.label5.Text = "Código | Despesa | Descrição:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkListarTodos
            // 
            this.chkListarTodos.AutoSize = true;
            this.chkListarTodos.Location = new System.Drawing.Point(733, 21);
            this.chkListarTodos.Name = "chkListarTodos";
            this.chkListarTodos.Size = new System.Drawing.Size(102, 20);
            this.chkListarTodos.TabIndex = 17;
            this.chkListarTodos.Text = "Listar Todos";
            this.chkListarTodos.UseVisualStyleBackColor = true;
            // 
            // btnReplicar
            // 
            this.btnReplicar.AccessibleDescription = "";
            this.btnReplicar.AccessibleName = "";
            this.btnReplicar.BackColor = System.Drawing.SystemColors.Control;
            this.btnReplicar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnReplicar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnReplicar.Image = ((System.Drawing.Image)(resources.GetObject("btnReplicar.Image")));
            this.btnReplicar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReplicar.Location = new System.Drawing.Point(550, 13);
            this.btnReplicar.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnReplicar.Name = "btnReplicar";
            this.btnReplicar.Size = new System.Drawing.Size(117, 40);
            this.btnReplicar.TabIndex = 12;
            this.btnReplicar.Tag = "";
            this.btnReplicar.Text = "      &Replicar";
            this.toolTip1.SetToolTip(this.btnReplicar, "F5 - Consultar");
            this.btnReplicar.UseVisualStyleBackColor = false;
            this.btnReplicar.Click += new System.EventHandler(this.btnReplicar_Click);
            // 
            // frmSelecionarLancamentoDespesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(987, 594);
            this.Controls.Add(this.chkListarTodos);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtPesquisar);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSelecionarLancamentoDespesa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lançamento Despesa";
            this.Load += new System.EventHandler(this.frmSelecionarLancamentoDespesa_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip1;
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
        private System.Windows.Forms.CheckBox chkListarTodos;
        internal System.Windows.Forms.Button btnReplicar;
    }
}
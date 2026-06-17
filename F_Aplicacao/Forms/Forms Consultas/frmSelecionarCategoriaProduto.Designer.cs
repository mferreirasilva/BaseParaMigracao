namespace F_Aplicacao.Forms.Forms_Consultas
{
    partial class frmSelecionarCategoriaProduto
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtPesquisar = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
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
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPesquisar
            // 
            this.txtPesquisar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.txtPesquisar.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtPesquisar.BorderRadius = 10;
            this.txtPesquisar.BorderSize = 1;
            this.txtPesquisar.Location = new System.Drawing.Point(159, 22);
            this.txtPesquisar.Margin = new System.Windows.Forms.Padding(4);
            this.txtPesquisar.Multiline = false;
            this.txtPesquisar.Name = "txtPesquisar";
            this.txtPesquisar.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtPesquisar.PasswordChar = false;
            this.txtPesquisar.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPesquisar.PlaceholderText = "";
            this.txtPesquisar.Size = new System.Drawing.Size(473, 28);
            this.txtPesquisar.TabIndex = 30;
            this.txtPesquisar.Texts = "";
            this.txtPesquisar.UnderlinedStyle = false;
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(639, 25);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(118, 22);
            this.chkAtivo.TabIndex = 29;
            this.chkAtivo.Text = "Listar Inativos";
            this.chkAtivo.UseVisualStyleBackColor = true;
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
            this.groupBox1.Location = new System.Drawing.Point(136, 331);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(756, 67);
            this.groupBox1.TabIndex = 28;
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
            this.btnImprimir.Location = new System.Drawing.Point(505, 20);
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(4);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(116, 37);
            this.btnImprimir.TabIndex = 6;
            this.btnImprimir.Tag = "";
            this.btnImprimir.Text = "      &Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = true;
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
            this.btnSelecionar.TabIndex = 11;
            this.btnSelecionar.Tag = "";
            this.btnSelecionar.Text = "      S&elecionar";
            this.btnSelecionar.UseVisualStyleBackColor = true;
            // 
            // btnSair
            // 
            this.btnSair.AccessibleDescription = "";
            this.btnSair.AccessibleName = "";
            this.btnSair.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSair.DialogResult = System.Windows.Forms.DialogResult.Cancel;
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
            this.btnSair.UseVisualStyleBackColor = true;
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
            this.btnnovo.UseVisualStyleBackColor = true;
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
            this.btnAlterar.UseVisualStyleBackColor = true;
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
            this.btnCosultar.UseVisualStyleBackColor = true;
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
            this.btnExcluir.UseVisualStyleBackColor = true;
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            this.dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(15, 62);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersVisible = false;
            this.dataGrid.RowHeadersWidth = 20;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(877, 263);
            this.dataGrid.TabIndex = 27;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisar.Location = new System.Drawing.Point(776, 17);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(116, 37);
            this.btnPesquisar.TabIndex = 26;
            this.btnPesquisar.Text = "       &Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Visible = false;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(12, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 20);
            this.label5.TabIndex = 25;
            this.label5.Text = "Código | Descrição:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmSelecionarCategoriaProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(905, 414);
            this.Controls.Add(this.txtPesquisar);
            this.Controls.Add(this.chkAtivo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.label5);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmSelecionarCategoriaProduto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Selecionar Categoria Produto";
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private A_Forms_Personalizados.MFTextBoxRounded txtPesquisar;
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
        internal System.Windows.Forms.Label label5;
    }
}
namespace F_Aplicacao.Forms.Forms_Consultas
{
    partial class frmConsultaValoresTipoDesp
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbTipoPagto = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPagtoRel = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbTipoDesp = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.cmbMes = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.cmbAno = new System.Windows.Forms.ComboBox();
            this.lblPagto = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.txtValTotDesp = new System.Windows.Forms.TextBox();
            this.lblTotalDesp = new System.Windows.Forms.Label();
            this.btnDespesa = new System.Windows.Forms.Button();
            this.btnTipoDespesa = new System.Windows.Forms.Button();
            this.txtValTotMeta = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmbTipoPagto);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbPagtoRel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cmbTipoDesp);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btnLimpar);
            this.panel1.Controls.Add(this.cmbMes);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.btnPesquisar);
            this.panel1.Controls.Add(this.cmbAno);
            this.panel1.Controls.Add(this.lblPagto);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(941, 93);
            this.panel1.TabIndex = 0;
            // 
            // cmbTipoPagto
            // 
            this.cmbTipoPagto.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbTipoPagto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoPagto.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbTipoPagto.FormattingEnabled = true;
            this.cmbTipoPagto.Items.AddRange(new object[] {
            "Cartão",
            "Fatura Cartão",
            "Outros",
            "Outros C/ Cartão",
            "Outros C/ Fartura",
            "Todos"});
            this.cmbTipoPagto.Location = new System.Drawing.Point(564, 40);
            this.cmbTipoPagto.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTipoPagto.Name = "cmbTipoPagto";
            this.cmbTipoPagto.Size = new System.Drawing.Size(104, 24);
            this.cmbTipoPagto.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(563, 15);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 18);
            this.label2.TabIndex = 154;
            this.label2.Text = "Tipo Pagto";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbPagtoRel
            // 
            this.cmbPagtoRel.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbPagtoRel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPagtoRel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbPagtoRel.FormattingEnabled = true;
            this.cmbPagtoRel.Items.AddRange(new object[] {
            "Não",
            "Sim"});
            this.cmbPagtoRel.Location = new System.Drawing.Point(452, 40);
            this.cmbPagtoRel.Margin = new System.Windows.Forms.Padding(4);
            this.cmbPagtoRel.Name = "cmbPagtoRel";
            this.cmbPagtoRel.Size = new System.Drawing.Size(104, 24);
            this.cmbPagtoRel.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(451, 15);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 18);
            this.label1.TabIndex = 152;
            this.label1.Text = "Pagto. Rel.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbTipoDesp
            // 
            this.cmbTipoDesp.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbTipoDesp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoDesp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbTipoDesp.FormattingEnabled = true;
            this.cmbTipoDesp.Location = new System.Drawing.Point(15, 40);
            this.cmbTipoDesp.Margin = new System.Windows.Forms.Padding(4);
            this.cmbTipoDesp.Name = "cmbTipoDesp";
            this.cmbTipoDesp.Size = new System.Drawing.Size(163, 24);
            this.cmbTipoDesp.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 15);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 18);
            this.label6.TabIndex = 150;
            this.label6.Text = "Tipo Despesa";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Image = global::F_Aplicacao.Properties.Resources.Exclusao;
            this.btnLimpar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpar.Location = new System.Drawing.Point(802, 33);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(129, 36);
            this.btnLimpar.TabIndex = 7;
            this.btnLimpar.Text = "       &Limpar Filtros";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // cmbMes
            // 
            this.cmbMes.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMes.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbMes.FormattingEnabled = true;
            this.cmbMes.Items.AddRange(new object[] {
            "Todos",
            "Janeiro",
            "Fevereiro",
            "Março",
            "Abril",
            "Maio",
            "Junho",
            "Julho",
            "Agosto",
            "Setembro",
            "Outubro",
            "Novembro",
            "Dezembro"});
            this.cmbMes.Location = new System.Drawing.Point(284, 40);
            this.cmbMes.Margin = new System.Windows.Forms.Padding(4);
            this.cmbMes.Name = "cmbMes";
            this.cmbMes.Size = new System.Drawing.Size(160, 24);
            this.cmbMes.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(284, 15);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 18);
            this.label4.TabIndex = 148;
            this.label4.Text = "Mês";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisar.Location = new System.Drawing.Point(676, 33);
            this.btnPesquisar.Margin = new System.Windows.Forms.Padding(4);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(114, 36);
            this.btnPesquisar.TabIndex = 6;
            this.btnPesquisar.Text = "       &Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // cmbAno
            // 
            this.cmbAno.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbAno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAno.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbAno.FormattingEnabled = true;
            this.cmbAno.Items.AddRange(new object[] {
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029",
            "2030",
            "2031",
            "2032",
            "2033",
            "2034"});
            this.cmbAno.Location = new System.Drawing.Point(186, 40);
            this.cmbAno.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAno.Name = "cmbAno";
            this.cmbAno.Size = new System.Drawing.Size(90, 24);
            this.cmbAno.TabIndex = 2;
            // 
            // lblPagto
            // 
            this.lblPagto.AutoSize = true;
            this.lblPagto.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagto.Location = new System.Drawing.Point(185, 15);
            this.lblPagto.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPagto.Name = "lblPagto";
            this.lblPagto.Size = new System.Drawing.Size(33, 18);
            this.lblPagto.TabIndex = 143;
            this.lblPagto.Text = "Ano";
            this.lblPagto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGrid);
            this.panel2.Location = new System.Drawing.Point(13, 112);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(941, 260);
            this.panel2.TabIndex = 151;
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            this.dataGrid.AllowUserToResizeColumns = false;
            this.dataGrid.AllowUserToResizeRows = false;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGrid.Location = new System.Drawing.Point(0, 0);
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dataGrid.Size = new System.Drawing.Size(941, 260);
            this.dataGrid.TabIndex = 0;
            // 
            // txtValTotDesp
            // 
            this.txtValTotDesp.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtValTotDesp.Cursor = System.Windows.Forms.Cursors.No;
            this.txtValTotDesp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValTotDesp.ForeColor = System.Drawing.Color.Black;
            this.txtValTotDesp.Location = new System.Drawing.Point(771, 397);
            this.txtValTotDesp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtValTotDesp.Multiline = true;
            this.txtValTotDesp.Name = "txtValTotDesp";
            this.txtValTotDesp.ReadOnly = true;
            this.txtValTotDesp.Size = new System.Drawing.Size(183, 31);
            this.txtValTotDesp.TabIndex = 156;
            this.txtValTotDesp.Text = "R$ 0,00";
            this.txtValTotDesp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTotalDesp
            // 
            this.lblTotalDesp.AutoSize = true;
            this.lblTotalDesp.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalDesp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDesp.ForeColor = System.Drawing.Color.Black;
            this.lblTotalDesp.Location = new System.Drawing.Point(820, 372);
            this.lblTotalDesp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalDesp.Name = "lblTotalDesp";
            this.lblTotalDesp.Size = new System.Drawing.Size(134, 20);
            this.lblTotalDesp.TabIndex = 157;
            this.lblTotalDesp.Text = "Total Despesas";
            // 
            // btnDespesa
            // 
            this.btnDespesa.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnDespesa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDespesa.Location = new System.Drawing.Point(13, 397);
            this.btnDespesa.Name = "btnDespesa";
            this.btnDespesa.Size = new System.Drawing.Size(119, 37);
            this.btnDespesa.TabIndex = 8;
            this.btnDespesa.Text = "       &Despesa";
            this.btnDespesa.UseVisualStyleBackColor = true;
            this.btnDespesa.Click += new System.EventHandler(this.btnDespesa_Click);
            // 
            // btnTipoDespesa
            // 
            this.btnTipoDespesa.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnTipoDespesa.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTipoDespesa.Location = new System.Drawing.Point(138, 397);
            this.btnTipoDespesa.Name = "btnTipoDespesa";
            this.btnTipoDespesa.Size = new System.Drawing.Size(167, 37);
            this.btnTipoDespesa.TabIndex = 9;
            this.btnTipoDespesa.Text = "       &Tipo de Despesa";
            this.btnTipoDespesa.UseVisualStyleBackColor = true;
            this.btnTipoDespesa.Click += new System.EventHandler(this.btnTipoDespesa_Click);
            // 
            // txtValTotMeta
            // 
            this.txtValTotMeta.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtValTotMeta.Cursor = System.Windows.Forms.Cursors.No;
            this.txtValTotMeta.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValTotMeta.ForeColor = System.Drawing.Color.Black;
            this.txtValTotMeta.Location = new System.Drawing.Point(577, 397);
            this.txtValTotMeta.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtValTotMeta.Multiline = true;
            this.txtValTotMeta.Name = "txtValTotMeta";
            this.txtValTotMeta.ReadOnly = true;
            this.txtValTotMeta.Size = new System.Drawing.Size(183, 31);
            this.txtValTotMeta.TabIndex = 158;
            this.txtValTotMeta.Text = "R$ 0,00";
            this.txtValTotMeta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(666, 372);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 20);
            this.label3.TabIndex = 159;
            this.label3.Text = "Total Meta";
            // 
            // frmConsultaValoresTipoDesp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(967, 449);
            this.Controls.Add(this.txtValTotMeta);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnTipoDespesa);
            this.Controls.Add(this.btnDespesa);
            this.Controls.Add(this.txtValTotDesp);
            this.Controls.Add(this.lblTotalDesp);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConsultaValoresTipoDesp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consulta Valores Por Tipo Despesa";
            this.Load += new System.EventHandler(this.frmConsultaValoresTipoDesp_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.ComboBox cmbTipoDesp;
        internal System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnLimpar;
        internal System.Windows.Forms.ComboBox cmbMes;
        internal System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Panel panel2;
        internal System.Windows.Forms.TextBox txtValTotDesp;
        internal System.Windows.Forms.Label lblTotalDesp;
        private System.Windows.Forms.DataGridView dataGrid;
        internal System.Windows.Forms.ComboBox cmbPagtoRel;
        internal System.Windows.Forms.Label label1;
        internal System.Windows.Forms.ComboBox cmbAno;
        internal System.Windows.Forms.Label lblPagto;
        private System.Windows.Forms.Button btnDespesa;
        private System.Windows.Forms.Button btnTipoDespesa;
        internal System.Windows.Forms.ComboBox cmbTipoPagto;
        internal System.Windows.Forms.Label label2;
        internal System.Windows.Forms.TextBox txtValTotMeta;
        internal System.Windows.Forms.Label label3;
    }
}
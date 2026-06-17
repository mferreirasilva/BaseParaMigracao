namespace F_Aplicacao
{
    partial class frmGridRecorrenciaDespesa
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grbRecor = new System.Windows.Forms.GroupBox();
            this.lblSeqRecor = new System.Windows.Forms.Label();
            this.Label19 = new System.Windows.Forms.Label();
            this.datagridRecorrencia = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Vencimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Valor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumRecor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Seq_Recor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnSair = new System.Windows.Forms.Button();
            this.btnGerarParcela = new System.Windows.Forms.Button();
            this.btnCarregar = new System.Windows.Forms.Button();
            this.TextBox4 = new System.Windows.Forms.TextBox();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.txtVenc = new System.Windows.Forms.DateTimePicker();
            this.Label14 = new System.Windows.Forms.Label();
            this.Label8 = new System.Windows.Forms.Label();
            this.lblRecor = new System.Windows.Forms.Label();
            this.txtQtdeRecor = new System.Windows.Forms.TextBox();
            this.txtFimRecor = new System.Windows.Forms.TextBox();
            this.lblInicioRecor = new System.Windows.Forms.Label();
            this.txtInicioRecor = new System.Windows.Forms.TextBox();
            this.lblFimRecor = new System.Windows.Forms.Label();
            this.grbRecor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagridRecorrencia)).BeginInit();
            this.SuspendLayout();
            // 
            // grbRecor
            // 
            this.grbRecor.Controls.Add(this.lblSeqRecor);
            this.grbRecor.Controls.Add(this.Label19);
            this.grbRecor.Controls.Add(this.datagridRecorrencia);
            this.grbRecor.Location = new System.Drawing.Point(12, 231);
            this.grbRecor.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grbRecor.Name = "grbRecor";
            this.grbRecor.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grbRecor.Size = new System.Drawing.Size(454, 229);
            this.grbRecor.TabIndex = 54;
            this.grbRecor.TabStop = false;
            // 
            // lblSeqRecor
            // 
            this.lblSeqRecor.AutoSize = true;
            this.lblSeqRecor.Location = new System.Drawing.Point(649, 108);
            this.lblSeqRecor.Name = "lblSeqRecor";
            this.lblSeqRecor.Size = new System.Drawing.Size(16, 18);
            this.lblSeqRecor.TabIndex = 64;
            this.lblSeqRecor.Text = "0";
            this.lblSeqRecor.Visible = false;
            // 
            // Label19
            // 
            this.Label19.AutoSize = true;
            this.Label19.Location = new System.Drawing.Point(647, 89);
            this.Label19.Name = "Label19";
            this.Label19.Size = new System.Drawing.Size(133, 18);
            this.Label19.TabIndex = 65;
            this.Label19.Text = "Recorrencia Zerada";
            this.Label19.Visible = false;
            // 
            // datagridRecorrencia
            // 
            this.datagridRecorrencia.AllowUserToAddRows = false;
            this.datagridRecorrencia.AllowUserToDeleteRows = false;
            this.datagridRecorrencia.BackgroundColor = System.Drawing.Color.White;
            this.datagridRecorrencia.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datagridRecorrencia.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.Vencimento,
            this.Valor,
            this.NumRecor,
            this.Seq_Recor});
            this.datagridRecorrencia.Location = new System.Drawing.Point(11, 20);
            this.datagridRecorrencia.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.datagridRecorrencia.Name = "datagridRecorrencia";
            this.datagridRecorrencia.ReadOnly = true;
            this.datagridRecorrencia.RowHeadersWidth = 20;
            this.datagridRecorrencia.Size = new System.Drawing.Size(432, 197);
            this.datagridRecorrencia.TabIndex = 0;
            // 
            // Id
            // 
            this.Id.DataPropertyName = "IdParc";
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            this.Id.DefaultCellStyle = dataGridViewCellStyle1;
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            this.Id.ReadOnly = true;
            // 
            // Vencimento
            // 
            this.Vencimento.DataPropertyName = "DataVenc";
            dataGridViewCellStyle2.Format = "d";
            dataGridViewCellStyle2.NullValue = null;
            this.Vencimento.DefaultCellStyle = dataGridViewCellStyle2;
            this.Vencimento.HeaderText = "Vencimento";
            this.Vencimento.Name = "Vencimento";
            this.Vencimento.ReadOnly = true;
            // 
            // Valor
            // 
            this.Valor.DataPropertyName = "ValDesp";
            dataGridViewCellStyle3.Format = "C2";
            dataGridViewCellStyle3.NullValue = null;
            this.Valor.DefaultCellStyle = dataGridViewCellStyle3;
            this.Valor.HeaderText = "Valor";
            this.Valor.Name = "Valor";
            this.Valor.ReadOnly = true;
            // 
            // NumRecor
            // 
            this.NumRecor.DataPropertyName = "NumRecor";
            this.NumRecor.HeaderText = "Nº Parcelas";
            this.NumRecor.Name = "NumRecor";
            this.NumRecor.ReadOnly = true;
            this.NumRecor.Width = 110;
            // 
            // Seq_Recor
            // 
            this.Seq_Recor.DataPropertyName = "Seq_Recor";
            this.Seq_Recor.HeaderText = "Seq. Recor";
            this.Seq_Recor.Name = "Seq_Recor";
            this.Seq_Recor.ReadOnly = true;
            this.Seq_Recor.Visible = false;
            // 
            // btnSair
            // 
            this.btnSair.AccessibleDescription = "";
            this.btnSair.AccessibleName = "";
            this.btnSair.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSair.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnSair.Image = global::F_Aplicacao.Properties.Resources.Sair;
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSair.Location = new System.Drawing.Point(350, 478);
            this.btnSair.Margin = new System.Windows.Forms.Padding(4);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(116, 37);
            this.btnSair.TabIndex = 55;
            this.btnSair.Tag = "";
            this.btnSair.Text = "     &Sair";
            this.toolTip1.SetToolTip(this.btnSair, "ESC - Sair");
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnGerarParcela
            // 
            this.btnGerarParcela.AccessibleDescription = "";
            this.btnGerarParcela.AccessibleName = "";
            this.btnGerarParcela.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGerarParcela.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnGerarParcela.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGerarParcela.Location = new System.Drawing.Point(12, 155);
            this.btnGerarParcela.Margin = new System.Windows.Forms.Padding(4);
            this.btnGerarParcela.Name = "btnGerarParcela";
            this.btnGerarParcela.Size = new System.Drawing.Size(116, 37);
            this.btnGerarParcela.TabIndex = 88;
            this.btnGerarParcela.Tag = "";
            this.btnGerarParcela.Text = "Gerar Parcela";
            this.toolTip1.SetToolTip(this.btnGerarParcela, "ESC - Sair");
            this.btnGerarParcela.UseVisualStyleBackColor = true;
            this.btnGerarParcela.Click += new System.EventHandler(this.btnGerarParcela_Click);
            // 
            // btnCarregar
            // 
            this.btnCarregar.AccessibleDescription = "";
            this.btnCarregar.AccessibleName = "";
            this.btnCarregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCarregar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnCarregar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCarregar.Location = new System.Drawing.Point(136, 155);
            this.btnCarregar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCarregar.Name = "btnCarregar";
            this.btnCarregar.Size = new System.Drawing.Size(116, 37);
            this.btnCarregar.TabIndex = 89;
            this.btnCarregar.Tag = "";
            this.btnCarregar.Text = "Gerar Parcela";
            this.toolTip1.SetToolTip(this.btnCarregar, "ESC - Sair");
            this.btnCarregar.UseVisualStyleBackColor = true;
            // 
            // TextBox4
            // 
            this.TextBox4.BackColor = System.Drawing.Color.White;
            this.TextBox4.Location = new System.Drawing.Point(12, 38);
            this.TextBox4.Name = "TextBox4";
            this.TextBox4.ReadOnly = true;
            this.TextBox4.Size = new System.Drawing.Size(28, 26);
            this.TextBox4.TabIndex = 75;
            this.TextBox4.TabStop = false;
            this.TextBox4.Text = "R$";
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(38, 38);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(84, 26);
            this.txtValor.TabIndex = 72;
            this.txtValor.TextChanged += new System.EventHandler(this.txtValor_TextChanged);
            // 
            // txtVenc
            // 
            this.txtVenc.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtVenc.Location = new System.Drawing.Point(131, 39);
            this.txtVenc.Name = "txtVenc";
            this.txtVenc.Size = new System.Drawing.Size(118, 26);
            this.txtVenc.TabIndex = 71;
            // 
            // Label14
            // 
            this.Label14.Location = new System.Drawing.Point(128, 9);
            this.Label14.Name = "Label14";
            this.Label14.Size = new System.Drawing.Size(121, 21);
            this.Label14.TabIndex = 74;
            this.Label14.Text = "Vencimento";
            this.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label8
            // 
            this.Label8.Location = new System.Drawing.Point(12, 9);
            this.Label8.Name = "Label8";
            this.Label8.Size = new System.Drawing.Size(110, 21);
            this.Label8.TabIndex = 73;
            this.Label8.Text = "Valor Despesa ";
            this.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRecor
            // 
            this.lblRecor.Location = new System.Drawing.Point(12, 83);
            this.lblRecor.Name = "lblRecor";
            this.lblRecor.Size = new System.Drawing.Size(128, 21);
            this.lblRecor.TabIndex = 77;
            this.lblRecor.Text = "Qtde. Recorrência";
            this.lblRecor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtQtdeRecor
            // 
            this.txtQtdeRecor.Location = new System.Drawing.Point(12, 112);
            this.txtQtdeRecor.Name = "txtQtdeRecor";
            this.txtQtdeRecor.Size = new System.Drawing.Size(56, 26);
            this.txtQtdeRecor.TabIndex = 76;
            // 
            // txtFimRecor
            // 
            this.txtFimRecor.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtFimRecor.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtFimRecor.Location = new System.Drawing.Point(295, 112);
            this.txtFimRecor.Name = "txtFimRecor";
            this.txtFimRecor.Size = new System.Drawing.Size(56, 26);
            this.txtFimRecor.TabIndex = 86;
            this.txtFimRecor.Text = "0";
            // 
            // lblInicioRecor
            // 
            this.lblInicioRecor.Location = new System.Drawing.Point(162, 83);
            this.lblInicioRecor.Name = "lblInicioRecor";
            this.lblInicioRecor.Size = new System.Drawing.Size(127, 21);
            this.lblInicioRecor.TabIndex = 85;
            this.lblInicioRecor.Text = "Inicio Recorrência";
            this.lblInicioRecor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtInicioRecor
            // 
            this.txtInicioRecor.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtInicioRecor.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtInicioRecor.Location = new System.Drawing.Point(165, 112);
            this.txtInicioRecor.Name = "txtInicioRecor";
            this.txtInicioRecor.Size = new System.Drawing.Size(56, 26);
            this.txtInicioRecor.TabIndex = 84;
            this.txtInicioRecor.Text = "0";
            // 
            // lblFimRecor
            // 
            this.lblFimRecor.Location = new System.Drawing.Point(292, 83);
            this.lblFimRecor.Name = "lblFimRecor";
            this.lblFimRecor.Size = new System.Drawing.Size(111, 21);
            this.lblFimRecor.TabIndex = 87;
            this.lblFimRecor.Text = "Fim Recorrência";
            this.lblFimRecor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmGridRecorrenciaDespesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(680, 515);
            this.ControlBox = false;
            this.Controls.Add(this.btnCarregar);
            this.Controls.Add(this.btnGerarParcela);
            this.Controls.Add(this.txtFimRecor);
            this.Controls.Add(this.lblInicioRecor);
            this.Controls.Add(this.txtInicioRecor);
            this.Controls.Add(this.lblFimRecor);
            this.Controls.Add(this.lblRecor);
            this.Controls.Add(this.txtQtdeRecor);
            this.Controls.Add(this.TextBox4);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.txtVenc);
            this.Controls.Add(this.Label14);
            this.Controls.Add(this.Label8);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.grbRecor);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmGridRecorrenciaDespesa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Recorrência Despesa";
            this.Load += new System.EventHandler(this.frmGridRecorrenciaDespesa_Load);
            this.grbRecor.ResumeLayout(false);
            this.grbRecor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagridRecorrencia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.GroupBox grbRecor;
        internal System.Windows.Forms.Label lblSeqRecor;
        internal System.Windows.Forms.Label Label19;
        internal System.Windows.Forms.DataGridView datagridRecorrencia;
        private System.Windows.Forms.ToolTip toolTip1;
        internal System.Windows.Forms.Button btnSair;
        internal System.Windows.Forms.TextBox TextBox4;
        internal System.Windows.Forms.TextBox txtValor;
        internal System.Windows.Forms.DateTimePicker txtVenc;
        internal System.Windows.Forms.Label Label14;
        internal System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label lblRecor;
        internal System.Windows.Forms.TextBox txtQtdeRecor;
        internal System.Windows.Forms.TextBox txtFimRecor;
        internal System.Windows.Forms.Label lblInicioRecor;
        internal System.Windows.Forms.TextBox txtInicioRecor;
        internal System.Windows.Forms.Label lblFimRecor;
        internal System.Windows.Forms.Button btnGerarParcela;
        internal System.Windows.Forms.Button btnCarregar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Vencimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn Valor;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumRecor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Seq_Recor;

    }
}
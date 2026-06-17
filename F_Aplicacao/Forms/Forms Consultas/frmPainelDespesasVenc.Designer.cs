namespace F_Aplicacao
{
    partial class frmPainelDespesasVenc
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
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.txtDataVenc = new System.Windows.Forms.MaskedTextBox();
            this.lblDataVenc = new System.Windows.Forms.Label();
            this.txtContasPagar = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Gainsboro;
            this.dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(13, 44);
            this.dataGrid.Margin = new System.Windows.Forms.Padding(4);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersVisible = false;
            this.dataGrid.RowHeadersWidth = 20;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(965, 467);
            this.dataGrid.TabIndex = 19;
            this.dataGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGrid_CellDoubleClick);
            // 
            // txtDataVenc
            // 
            this.txtDataVenc.BackColor = System.Drawing.Color.White;
            this.txtDataVenc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDataVenc.Location = new System.Drawing.Point(179, 8);
            this.txtDataVenc.Margin = new System.Windows.Forms.Padding(4);
            this.txtDataVenc.Mask = "00/00/0000";
            this.txtDataVenc.Name = "txtDataVenc";
            this.txtDataVenc.ReadOnly = true;
            this.txtDataVenc.Size = new System.Drawing.Size(114, 26);
            this.txtDataVenc.TabIndex = 21;
            this.txtDataVenc.ValidatingType = typeof(System.DateTime);
            this.txtDataVenc.Visible = false;
            this.txtDataVenc.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtDataVenc_MaskInputRejected);
            // 
            // lblDataVenc
            // 
            this.lblDataVenc.AutoSize = true;
            this.lblDataVenc.BackColor = System.Drawing.SystemColors.Control;
            this.lblDataVenc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataVenc.ForeColor = System.Drawing.Color.Black;
            this.lblDataVenc.Location = new System.Drawing.Point(16, 11);
            this.lblDataVenc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDataVenc.Name = "lblDataVenc";
            this.lblDataVenc.Size = new System.Drawing.Size(151, 20);
            this.lblDataVenc.TabIndex = 20;
            this.lblDataVenc.Text = "Despesas Vencidas";
            // 
            // txtContasPagar
            // 
            this.txtContasPagar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtContasPagar.Cursor = System.Windows.Forms.Cursors.No;
            this.txtContasPagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContasPagar.ForeColor = System.Drawing.Color.Red;
            this.txtContasPagar.Location = new System.Drawing.Point(826, 553);
            this.txtContasPagar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtContasPagar.Multiline = true;
            this.txtContasPagar.Name = "txtContasPagar";
            this.txtContasPagar.ReadOnly = true;
            this.txtContasPagar.Size = new System.Drawing.Size(152, 31);
            this.txtContasPagar.TabIndex = 43;
            this.txtContasPagar.Text = "R$  0,00";
            this.txtContasPagar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // Label2
            // 
            this.Label2.AutoSize = true;
            this.Label2.BackColor = System.Drawing.SystemColors.Control;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.Color.Black;
            this.Label2.Location = new System.Drawing.Point(788, 528);
            this.Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label2.Name = "Label2";
            this.Label2.Size = new System.Drawing.Size(190, 20);
            this.Label2.TabIndex = 44;
            this.Label2.Text = "Total Contas Vencidas";
            // 
            // frmPainelDespesasVenc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(991, 598);
            this.Controls.Add(this.txtContasPagar);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.txtDataVenc);
            this.Controls.Add(this.lblDataVenc);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "frmPainelDespesasVenc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Painel Despesas Vencidas";
            this.Load += new System.EventHandler(this.frmPainelDespesasVenc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGrid;
        private System.Windows.Forms.MaskedTextBox txtDataVenc;
        private System.Windows.Forms.Label lblDataVenc;
        internal System.Windows.Forms.TextBox txtContasPagar;
        internal System.Windows.Forms.Label Label2;
    }
}
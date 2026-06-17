namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class frmTrocarEmpresa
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
            this.btnPesquisaEmp = new System.Windows.Forms.Button();
            this.txtAbrevEmpr = new System.Windows.Forms.TextBox();
            this.txtCodEmpr = new System.Windows.Forms.TextBox();
            this.Label16 = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnTrocar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPesquisaEmp
            // 
            this.btnPesquisaEmp.BackColor = System.Drawing.SystemColors.Control;
            this.btnPesquisaEmp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPesquisaEmp.Location = new System.Drawing.Point(313, 34);
            this.btnPesquisaEmp.Name = "btnPesquisaEmp";
            this.btnPesquisaEmp.Size = new System.Drawing.Size(31, 22);
            this.btnPesquisaEmp.TabIndex = 3;
            this.btnPesquisaEmp.Text = ". . .";
            this.btnPesquisaEmp.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPesquisaEmp.UseVisualStyleBackColor = false;
            this.btnPesquisaEmp.Click += new System.EventHandler(this.btnPesquisaEmp_Click);
            // 
            // txtAbrevEmpr
            // 
            this.txtAbrevEmpr.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtAbrevEmpr.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtAbrevEmpr.Location = new System.Drawing.Point(71, 34);
            this.txtAbrevEmpr.Name = "txtAbrevEmpr";
            this.txtAbrevEmpr.ReadOnly = true;
            this.txtAbrevEmpr.Size = new System.Drawing.Size(236, 26);
            this.txtAbrevEmpr.TabIndex = 2;
            this.txtAbrevEmpr.TabStop = false;
            // 
            // txtCodEmpr
            // 
            this.txtCodEmpr.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtCodEmpr.Location = new System.Drawing.Point(9, 34);
            this.txtCodEmpr.Name = "txtCodEmpr";
            this.txtCodEmpr.Size = new System.Drawing.Size(56, 26);
            this.txtCodEmpr.TabIndex = 1;
            this.txtCodEmpr.TabStop = false;
            // 
            // Label16
            // 
            this.Label16.AutoSize = true;
            this.Label16.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label16.Location = new System.Drawing.Point(12, 9);
            this.Label16.Name = "Label16";
            this.Label16.Size = new System.Drawing.Size(51, 18);
            this.Label16.TabIndex = 109;
            this.Label16.Text = "Código";
            this.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::F_Aplicacao.Properties.Resources.Cancelado;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(231, 127);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(116, 37);
            this.btnCancelar.TabIndex = 5;
            this.btnCancelar.Text = "      &Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnTrocar
            // 
            this.btnTrocar.Image = global::F_Aplicacao.Properties.Resources.Selecionar;
            this.btnTrocar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrocar.Location = new System.Drawing.Point(107, 127);
            this.btnTrocar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTrocar.Name = "btnTrocar";
            this.btnTrocar.Size = new System.Drawing.Size(116, 37);
            this.btnTrocar.TabIndex = 4;
            this.btnTrocar.Text = "       &Trocar";
            this.btnTrocar.UseVisualStyleBackColor = true;
            this.btnTrocar.Click += new System.EventHandler(this.btnTrocar_Click);
            // 
            // frmTrocarEmpresa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 178);
            this.ControlBox = false;
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnTrocar);
            this.Controls.Add(this.btnPesquisaEmp);
            this.Controls.Add(this.txtAbrevEmpr);
            this.Controls.Add(this.txtCodEmpr);
            this.Controls.Add(this.Label16);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmTrocarEmpresa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trocar Empresa";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnPesquisaEmp;
        internal System.Windows.Forms.TextBox txtAbrevEmpr;
        internal System.Windows.Forms.TextBox txtCodEmpr;
        internal System.Windows.Forms.Label Label16;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnTrocar;
    }
}
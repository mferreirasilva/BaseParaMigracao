namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class CustomTextBox
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtCustom = new System.Windows.Forms.TextBox();
            this.lbltxt = new System.Windows.Forms.Label();
            this.labelTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // txtCustom
            // 
            this.txtCustom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCustom.Location = new System.Drawing.Point(8, 23);
            this.txtCustom.Multiline = true;
            this.txtCustom.Name = "txtCustom";
            this.txtCustom.Size = new System.Drawing.Size(186, 40);
            this.txtCustom.TabIndex = 1;
            this.txtCustom.Enter += new System.EventHandler(this.txtCustom_Enter);
            this.txtCustom.Leave += new System.EventHandler(this.txtCustom_Leave);
            // 
            // lbltxt
            // 
            this.lbltxt.AutoSize = true;
            this.lbltxt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltxt.Location = new System.Drawing.Point(21, 36);
            this.lbltxt.Name = "lbltxt";
            this.lbltxt.Size = new System.Drawing.Size(35, 15);
            this.lbltxt.TabIndex = 2;
            this.lbltxt.Text = "Texto";
            // 
            // labelTimer
            // 
            this.labelTimer.Interval = 1;
            this.labelTimer.Tick += new System.EventHandler(this.labelTimer_Tick);
            // 
            // CustomTextBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbltxt);
            this.Controls.Add(this.txtCustom);
            this.Name = "CustomTextBox";
            this.Size = new System.Drawing.Size(203, 94);
            this.Load += new System.EventHandler(this.frmCustomTextBox_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmCustomTextBox_Paint);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtCustom;
        private System.Windows.Forms.Label lbltxt;
        private System.Windows.Forms.Timer labelTimer;
    }
}

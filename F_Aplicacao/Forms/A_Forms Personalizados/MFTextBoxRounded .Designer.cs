namespace F_Aplicacao.Forms.A_Forms_Personalizados
{
    partial class MFTextBoxRounded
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
            this.textBoxRounded = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBoxRounded
            // 
            this.textBoxRounded.BackColor = System.Drawing.Color.WhiteSmoke;
            this.textBoxRounded.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxRounded.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxRounded.Location = new System.Drawing.Point(10, 7);
            this.textBoxRounded.Name = "textBoxRounded";
            this.textBoxRounded.Size = new System.Drawing.Size(230, 13);
            this.textBoxRounded.TabIndex = 0;
            this.textBoxRounded.Click += new System.EventHandler(this.textBoxRounded_Click);
            this.textBoxRounded.TextChanged += new System.EventHandler(this.textBoxRounded_TextChanged);
            this.textBoxRounded.Enter += new System.EventHandler(this.textBoxRounded_Enter);
            this.textBoxRounded.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxRounded_KeyDown);
            this.textBoxRounded.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxRounded_KeyPress);
            this.textBoxRounded.Leave += new System.EventHandler(this.textBoxRounded_Leave);
            this.textBoxRounded.MouseEnter += new System.EventHandler(this.textBoxRounded_MouseEnter);
            this.textBoxRounded.MouseLeave += new System.EventHandler(this.textBoxRounded_MouseLeave);
            // 
            // MFTextBoxRounded
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.textBoxRounded);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MFTextBoxRounded";
            this.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.Size = new System.Drawing.Size(250, 30);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBoxRounded;
    }
}

namespace F_Aplicacao
{
    partial class frmModeloCadastro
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
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGravar = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Label13 = new System.Windows.Forms.Label();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::F_Aplicacao.Properties.Resources.Cancelado;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(640, 4);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(116, 37);
            this.btnCancelar.TabIndex = 24;
            this.btnCancelar.Text = "      &Cancelar";
            this.toolTip1.SetToolTip(this.btnCancelar, "F8 - Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGravar
            // 
            this.btnGravar.Image = global::F_Aplicacao.Properties.Resources.Gravar;
            this.btnGravar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.Location = new System.Drawing.Point(516, 4);
            this.btnGravar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(116, 37);
            this.btnGravar.TabIndex = 23;
            this.btnGravar.Text = "       &Gravar";
            this.toolTip1.SetToolTip(this.btnGravar, "F1 - Gravar");
            this.btnGravar.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(760, 482);
            this.panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Label13);
            this.groupBox1.Controls.Add(this.txtdatalanc);
            this.groupBox1.Controls.Add(this.Label6);
            this.groupBox1.Controls.Add(this.txtuseralt);
            this.groupBox1.Controls.Add(this.Label9);
            this.groupBox1.Controls.Add(this.Label4);
            this.groupBox1.Controls.Add(this.txtuserlanc);
            this.groupBox1.Controls.Add(this.txtdataalt);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtCodigo);
            this.groupBox1.Controls.Add(this.txtDescricao);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(753, 476);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "Código";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 79);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 18);
            this.label2.TabIndex = 6;
            this.label2.Text = "Descrição";
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCodigo.Location = new System.Drawing.Point(7, 45);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(4);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.ReadOnly = true;
            this.txtCodigo.Size = new System.Drawing.Size(90, 26);
            this.txtCodigo.TabIndex = 4;
            this.txtCodigo.TabStop = false;
            this.txtCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(7, 101);
            this.txtDescricao.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(520, 26);
            this.txtDescricao.TabIndex = 5;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnCancelar);
            this.panel2.Controls.Add(this.btnGravar);
            this.panel2.Location = new System.Drawing.Point(12, 500);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(760, 50);
            this.panel2.TabIndex = 1;
            // 
            // Label13
            // 
            this.Label13.Location = new System.Drawing.Point(4, 551);
            this.Label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(151, 18);
            this.Label13.TabIndex = 15;
            this.Label13.Text = "Usuário Alteração";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.BackColor = System.Drawing.Color.White;
            this.txtdatalanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdatalanc.Location = new System.Drawing.Point(363, 516);
            this.txtdatalanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.ReadOnly = true;
            this.txtdatalanc.Size = new System.Drawing.Size(164, 26);
            this.txtdatalanc.TabIndex = 20;
            this.txtdatalanc.TabStop = false;
            // 
            // Label6
            // 
            this.Label6.Location = new System.Drawing.Point(360, 494);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(171, 18);
            this.Label6.TabIndex = 18;
            this.Label6.Text = "Data / Hora Lançamento";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtuseralt
            // 
            this.txtuseralt.BackColor = System.Drawing.Color.White;
            this.txtuseralt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuseralt.Location = new System.Drawing.Point(7, 573);
            this.txtuseralt.Margin = new System.Windows.Forms.Padding(4);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.ReadOnly = true;
            this.txtuseralt.Size = new System.Drawing.Size(148, 26);
            this.txtuseralt.TabIndex = 14;
            this.txtuseralt.TabStop = false;
            this.txtuseralt.Text = "1";
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(360, 550);
            this.Label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(164, 18);
            this.Label9.TabIndex = 19;
            this.Label9.Text = "Data / Hora Alteração";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label4
            // 
            this.Label4.Location = new System.Drawing.Point(4, 494);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(151, 18);
            this.Label4.TabIndex = 16;
            this.Label4.Text = "Usuário Lançamento";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.BackColor = System.Drawing.Color.White;
            this.txtuserlanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuserlanc.Location = new System.Drawing.Point(7, 516);
            this.txtuserlanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.ReadOnly = true;
            this.txtuserlanc.Size = new System.Drawing.Size(152, 26);
            this.txtuserlanc.TabIndex = 17;
            this.txtuserlanc.TabStop = false;
            this.txtuserlanc.Text = "1";
            // 
            // txtdataalt
            // 
            this.txtdataalt.BackColor = System.Drawing.Color.White;
            this.txtdataalt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdataalt.Location = new System.Drawing.Point(363, 572);
            this.txtdataalt.Margin = new System.Windows.Forms.Padding(4);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.ReadOnly = true;
            this.txtdataalt.Size = new System.Drawing.Size(164, 26);
            this.txtdataalt.TabIndex = 21;
            this.txtdataalt.TabStop = false;
            this.txtdataalt.Tag = "AtualizarGrid";
            // 
            // frmModeloCadastro
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 562);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmModeloCadastro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modelo de Formulário Casdastro";
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGravar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.TextBox txtDescricao;
        internal System.Windows.Forms.Label Label13;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        internal System.Windows.Forms.Label Label6;
        internal System.Windows.Forms.TextBox txtuseralt;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtuserlanc;
        internal System.Windows.Forms.MaskedTextBox txtdataalt;
    }
}
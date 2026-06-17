namespace F_Aplicacao
{
    partial class frmCadastroOrigemRendimento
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
            this.btnExcluir = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbBenef = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.Label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.cmbTipoRend = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::F_Aplicacao.Properties.Resources.Cancelado;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(435, 239);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(116, 37);
            this.btnCancelar.TabIndex = 6;
            this.btnCancelar.Text = "      &Cancelar";
            this.toolTip1.SetToolTip(this.btnCancelar, "F8 - Cancelar");
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGravar
            // 
            this.btnGravar.Image = global::F_Aplicacao.Properties.Resources.Gravar;
            this.btnGravar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.Location = new System.Drawing.Point(311, 239);
            this.btnGravar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(116, 37);
            this.btnGravar.TabIndex = 3;
            this.btnGravar.Text = "       &Gravar";
            this.toolTip1.SetToolTip(this.btnGravar, "F1 - Gravar");
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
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
            this.btnExcluir.Location = new System.Drawing.Point(310, 239);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(116, 37);
            this.btnExcluir.TabIndex = 5;
            this.btnExcluir.Tag = "";
            this.btnExcluir.Text = "   &Excluir";
            this.toolTip1.SetToolTip(this.btnExcluir, "F4 - Excluir esse registro");
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkAtivo);
            this.groupBox1.Controls.Add(this.cmbTipoRend);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cmbBenef);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.Label13);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtdatalanc);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.Label6);
            this.groupBox1.Controls.Add(this.txtCodigo);
            this.groupBox1.Controls.Add(this.txtuseralt);
            this.groupBox1.Controls.Add(this.txtDescricao);
            this.groupBox1.Controls.Add(this.Label9);
            this.groupBox1.Controls.Add(this.Label4);
            this.groupBox1.Controls.Add(this.txtuserlanc);
            this.groupBox1.Controls.Add(this.txtdataalt);
            this.groupBox1.Location = new System.Drawing.Point(13, 14);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(538, 217);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            // 
            // cmbBenef
            // 
            this.cmbBenef.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBenef.FormattingEnabled = true;
            this.cmbBenef.Location = new System.Drawing.Point(8, 169);
            this.cmbBenef.Name = "cmbBenef";
            this.cmbBenef.Size = new System.Drawing.Size(246, 26);
            this.cmbBenef.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(9, 148);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(159, 18);
            this.label7.TabIndex = 25;
            this.label7.Text = "Beneficiário Preferêncial";
            // 
            // Label13
            // 
            this.Label13.Location = new System.Drawing.Point(6, 308);
            this.Label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(151, 18);
            this.Label13.TabIndex = 5;
            this.Label13.Text = "Usuário Alteração";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 23);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(51, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código";
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.BackColor = System.Drawing.Color.White;
            this.txtdatalanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdatalanc.Location = new System.Drawing.Point(365, 273);
            this.txtdatalanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.ReadOnly = true;
            this.txtdatalanc.Size = new System.Drawing.Size(164, 26);
            this.txtdatalanc.TabIndex = 12;
            this.txtdatalanc.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 80);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Descrição";
            // 
            // Label6
            // 
            this.Label6.Location = new System.Drawing.Point(362, 251);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(171, 18);
            this.Label6.TabIndex = 10;
            this.Label6.Text = "Data / Hora Lançamento";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCodigo.Location = new System.Drawing.Point(8, 46);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(4);
            this.txtCodigo.Name = "txtCodigo";
            this.txtCodigo.ReadOnly = true;
            this.txtCodigo.Size = new System.Drawing.Size(90, 26);
            this.txtCodigo.TabIndex = 0;
            this.txtCodigo.TabStop = false;
            this.txtCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtuseralt
            // 
            this.txtuseralt.BackColor = System.Drawing.Color.White;
            this.txtuseralt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuseralt.Location = new System.Drawing.Point(9, 330);
            this.txtuseralt.Margin = new System.Windows.Forms.Padding(4);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.ReadOnly = true;
            this.txtuseralt.Size = new System.Drawing.Size(148, 26);
            this.txtuseralt.TabIndex = 4;
            this.txtuseralt.TabStop = false;
            this.txtuseralt.Text = "1";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(8, 102);
            this.txtDescricao.Margin = new System.Windows.Forms.Padding(4);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(521, 26);
            this.txtDescricao.TabIndex = 1;
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(362, 307);
            this.Label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(164, 18);
            this.Label9.TabIndex = 11;
            this.Label9.Text = "Data / Hora Alteração";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label4
            // 
            this.Label4.Location = new System.Drawing.Point(6, 251);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(151, 18);
            this.Label4.TabIndex = 8;
            this.Label4.Text = "Usuário Lançamento";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.BackColor = System.Drawing.Color.White;
            this.txtuserlanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuserlanc.Location = new System.Drawing.Point(9, 273);
            this.txtuserlanc.Margin = new System.Windows.Forms.Padding(4);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.ReadOnly = true;
            this.txtuserlanc.Size = new System.Drawing.Size(152, 26);
            this.txtuserlanc.TabIndex = 9;
            this.txtuserlanc.TabStop = false;
            this.txtuserlanc.Text = "1";
            // 
            // txtdataalt
            // 
            this.txtdataalt.BackColor = System.Drawing.Color.White;
            this.txtdataalt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdataalt.Location = new System.Drawing.Point(365, 329);
            this.txtdataalt.Margin = new System.Windows.Forms.Padding(4);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.ReadOnly = true;
            this.txtdataalt.Size = new System.Drawing.Size(164, 26);
            this.txtdataalt.TabIndex = 13;
            this.txtdataalt.TabStop = false;
            this.txtdataalt.Tag = "AtualizarGrid";
            // 
            // cmbTipoRend
            // 
            this.cmbTipoRend.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoRend.FormattingEnabled = true;
            this.cmbTipoRend.Location = new System.Drawing.Point(260, 169);
            this.cmbTipoRend.Name = "cmbTipoRend";
            this.cmbTipoRend.Size = new System.Drawing.Size(266, 26);
            this.cmbTipoRend.TabIndex = 26;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(259, 148);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 18);
            this.label3.TabIndex = 27;
            this.label3.Text = "Tipo Rendimento";
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(470, 46);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(59, 22);
            this.chkAtivo.TabIndex = 28;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // frmCadastroOrigemRendimento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(564, 290);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGravar);
            this.Controls.Add(this.btnExcluir);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmCadastroOrigemRendimento";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Origem Rendimento";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.GroupBox groupBox1;
        internal System.Windows.Forms.Label Label13;
        private System.Windows.Forms.Label label1;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        private System.Windows.Forms.Label label2;
        internal System.Windows.Forms.Label Label6;
        private System.Windows.Forms.TextBox txtCodigo;
        internal System.Windows.Forms.TextBox txtuseralt;
        private System.Windows.Forms.TextBox txtDescricao;
        internal System.Windows.Forms.Label Label9;
        internal System.Windows.Forms.Label Label4;
        internal System.Windows.Forms.TextBox txtuserlanc;
        internal System.Windows.Forms.MaskedTextBox txtdataalt;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGravar;
        private System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.ComboBox cmbBenef;
        private System.Windows.Forms.ComboBox cmbTipoRend;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkAtivo;
    }
}
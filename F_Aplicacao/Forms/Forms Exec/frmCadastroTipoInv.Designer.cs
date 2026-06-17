namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class frmCadastroTipoInv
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkAtivo = new System.Windows.Forms.CheckBox();
            this.cmbCatInv = new System.Windows.Forms.ComboBox();
            this.lblCatInv = new System.Windows.Forms.Label();
            this.cmbCodCat = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt = new System.Windows.Forms.TextBox();
            this.Label13 = new System.Windows.Forms.Label();
            this.lblCodigo = new System.Windows.Forms.Label();
            this.txtdatalanc = new System.Windows.Forms.MaskedTextBox();
            this.lblDesc = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.txtuseralt = new System.Windows.Forms.TextBox();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.Label9 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.txtuserlanc = new System.Windows.Forms.TextBox();
            this.txtdataalt = new System.Windows.Forms.MaskedTextBox();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGravar = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkAtivo);
            this.groupBox1.Controls.Add(this.cmbCatInv);
            this.groupBox1.Controls.Add(this.lblCatInv);
            this.groupBox1.Controls.Add(this.cmbCodCat);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt);
            this.groupBox1.Controls.Add(this.Label13);
            this.groupBox1.Controls.Add(this.lblCodigo);
            this.groupBox1.Controls.Add(this.txtdatalanc);
            this.groupBox1.Controls.Add(this.lblDesc);
            this.groupBox1.Controls.Add(this.Label6);
            this.groupBox1.Controls.Add(this.txtCodigo);
            this.groupBox1.Controls.Add(this.txtuseralt);
            this.groupBox1.Controls.Add(this.txtDescricao);
            this.groupBox1.Controls.Add(this.Label9);
            this.groupBox1.Controls.Add(this.Label4);
            this.groupBox1.Controls.Add(this.txtuserlanc);
            this.groupBox1.Controls.Add(this.txtdataalt);
            this.groupBox1.Location = new System.Drawing.Point(13, 14);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(538, 217);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            // 
            // chkAtivo
            // 
            this.chkAtivo.AutoSize = true;
            this.chkAtivo.Location = new System.Drawing.Point(470, 46);
            this.chkAtivo.Name = "chkAtivo";
            this.chkAtivo.Size = new System.Drawing.Size(59, 22);
            this.chkAtivo.TabIndex = 23;
            this.chkAtivo.Text = "Ativo";
            this.chkAtivo.UseVisualStyleBackColor = true;
            // 
            // cmbCatInv
            // 
            this.cmbCatInv.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCatInv.FormattingEnabled = true;
            this.cmbCatInv.Items.AddRange(new object[] {
            "Fundos",
            "Poupança",
            "Previdência Privada",
            "Renda Fixa",
            "Renda Variável"});
            this.cmbCatInv.Location = new System.Drawing.Point(367, 102);
            this.cmbCatInv.Name = "cmbCatInv";
            this.cmbCatInv.Size = new System.Drawing.Size(162, 26);
            this.cmbCatInv.TabIndex = 4;
            // 
            // lblCatInv
            // 
            this.lblCatInv.AutoSize = true;
            this.lblCatInv.Location = new System.Drawing.Point(372, 80);
            this.lblCatInv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCatInv.Name = "lblCatInv";
            this.lblCatInv.Size = new System.Drawing.Size(160, 18);
            this.lblCatInv.TabIndex = 22;
            this.lblCatInv.Text = "Categoria Investimento";
            // 
            // cmbCodCat
            // 
            this.cmbCodCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCodCat.FormattingEnabled = true;
            this.cmbCodCat.Location = new System.Drawing.Point(169, 485);
            this.cmbCodCat.Name = "cmbCodCat";
            this.cmbCodCat.Size = new System.Drawing.Size(67, 26);
            this.cmbCodCat.TabIndex = 19;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 493);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 18);
            this.label5.TabIndex = 16;
            this.label5.Text = "Cód. Cat";
            // 
            // txt
            // 
            this.txt.BackColor = System.Drawing.SystemColors.Info;
            this.txt.Location = new System.Drawing.Point(83, 485);
            this.txt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt.Name = "txt";
            this.txt.Size = new System.Drawing.Size(69, 26);
            this.txt.TabIndex = 17;
            this.txt.TabStop = false;
            this.txt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Label13
            // 
            this.Label13.Location = new System.Drawing.Point(10, 403);
            this.Label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label13.Name = "Label13";
            this.Label13.Size = new System.Drawing.Size(170, 20);
            this.Label13.TabIndex = 5;
            this.Label13.Text = "Usuário Alteração";
            this.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCodigo
            // 
            this.lblCodigo.AutoSize = true;
            this.lblCodigo.Location = new System.Drawing.Point(8, 23);
            this.lblCodigo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCodigo.Name = "lblCodigo";
            this.lblCodigo.Size = new System.Drawing.Size(51, 18);
            this.lblCodigo.TabIndex = 0;
            this.lblCodigo.Text = "Código";
            // 
            // txtdatalanc
            // 
            this.txtdatalanc.BackColor = System.Drawing.Color.White;
            this.txtdatalanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdatalanc.Location = new System.Drawing.Point(345, 370);
            this.txtdatalanc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtdatalanc.Mask = "00/00/0000 90:00:00";
            this.txtdatalanc.Name = "txtdatalanc";
            this.txtdatalanc.ReadOnly = true;
            this.txtdatalanc.Size = new System.Drawing.Size(184, 26);
            this.txtdatalanc.TabIndex = 12;
            this.txtdatalanc.TabStop = false;
            // 
            // lblDesc
            // 
            this.lblDesc.AutoSize = true;
            this.lblDesc.Location = new System.Drawing.Point(8, 80);
            this.lblDesc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDesc.Name = "lblDesc";
            this.lblDesc.Size = new System.Drawing.Size(70, 18);
            this.lblDesc.TabIndex = 2;
            this.lblDesc.Text = "Descrição";
            // 
            // Label6
            // 
            this.Label6.Location = new System.Drawing.Point(341, 342);
            this.Label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(188, 20);
            this.Label6.TabIndex = 10;
            this.Label6.Text = "Data / Hora Lançamento";
            this.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCodigo
            // 
            this.txtCodigo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCodigo.Location = new System.Drawing.Point(8, 46);
            this.txtCodigo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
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
            this.txtuseralt.Location = new System.Drawing.Point(12, 428);
            this.txtuseralt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtuseralt.Name = "txtuseralt";
            this.txtuseralt.ReadOnly = true;
            this.txtuseralt.Size = new System.Drawing.Size(166, 26);
            this.txtuseralt.TabIndex = 4;
            this.txtuseralt.TabStop = false;
            this.txtuseralt.Text = "1";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(8, 102);
            this.txtDescricao.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(352, 26);
            this.txtDescricao.TabIndex = 1;
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(345, 406);
            this.Label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(184, 20);
            this.Label9.TabIndex = 11;
            this.Label9.Text = "Data / Hora Alteração";
            this.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Label4
            // 
            this.Label4.Location = new System.Drawing.Point(10, 342);
            this.Label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Label4.Name = "Label4";
            this.Label4.Size = new System.Drawing.Size(170, 20);
            this.Label4.TabIndex = 8;
            this.Label4.Text = "Usuário Lançamento";
            this.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtuserlanc
            // 
            this.txtuserlanc.BackColor = System.Drawing.Color.White;
            this.txtuserlanc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtuserlanc.Location = new System.Drawing.Point(12, 367);
            this.txtuserlanc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtuserlanc.Name = "txtuserlanc";
            this.txtuserlanc.ReadOnly = true;
            this.txtuserlanc.Size = new System.Drawing.Size(170, 26);
            this.txtuserlanc.TabIndex = 9;
            this.txtuserlanc.TabStop = false;
            this.txtuserlanc.Text = "1";
            // 
            // txtdataalt
            // 
            this.txtdataalt.BackColor = System.Drawing.Color.White;
            this.txtdataalt.Cursor = System.Windows.Forms.Cursors.No;
            this.txtdataalt.Location = new System.Drawing.Point(345, 432);
            this.txtdataalt.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtdataalt.Mask = "00/00/0000 90:00:00";
            this.txtdataalt.Name = "txtdataalt";
            this.txtdataalt.ReadOnly = true;
            this.txtdataalt.Size = new System.Drawing.Size(184, 26);
            this.txtdataalt.TabIndex = 13;
            this.txtdataalt.TabStop = false;
            this.txtdataalt.Tag = "AtualizarGrid";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Image = global::F_Aplicacao.Properties.Resources.Cancelado;
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancelar.Location = new System.Drawing.Point(435, 241);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(116, 37);
            this.btnCancelar.TabIndex = 9;
            this.btnCancelar.Text = "      &Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGravar
            // 
            this.btnGravar.Image = global::F_Aplicacao.Properties.Resources.Gravar;
            this.btnGravar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGravar.Location = new System.Drawing.Point(311, 241);
            this.btnGravar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnGravar.Name = "btnGravar";
            this.btnGravar.Size = new System.Drawing.Size(116, 37);
            this.btnGravar.TabIndex = 8;
            this.btnGravar.Text = "       &Gravar";
            this.btnGravar.UseVisualStyleBackColor = true;
            this.btnGravar.Click += new System.EventHandler(this.btnGravar_Click);
            // 
            // frmCadastroTipoInv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(564, 296);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGravar);
            this.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmCadastroTipoInv";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Tipo Investimento";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chkAtivo;
        private System.Windows.Forms.ComboBox cmbCatInv;
        private System.Windows.Forms.Label lblCatInv;
        private System.Windows.Forms.ComboBox cmbCodCat;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt;
        internal System.Windows.Forms.Label Label13;
        private System.Windows.Forms.Label lblCodigo;
        internal System.Windows.Forms.MaskedTextBox txtdatalanc;
        private System.Windows.Forms.Label lblDesc;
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
    }
}
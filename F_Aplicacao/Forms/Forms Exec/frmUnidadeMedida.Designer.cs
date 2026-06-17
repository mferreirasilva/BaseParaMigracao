namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class frmUnidadeMedida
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnCancelar = new F_Aplicacao.Classes.MFButton();
            this.btnSalvar = new F_Aplicacao.Classes.MFButton();
            this.txtAbrev = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDesc = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCod = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.label14 = new System.Windows.Forms.Label();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnCancelar);
            this.panel2.Controls.Add(this.btnSalvar);
            this.panel2.Controls.Add(this.txtAbrev);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtDesc);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtCod);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Location = new System.Drawing.Point(8, 8);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(548, 206);
            this.panel2.TabIndex = 17;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.DarkBlue;
            this.btnCancelar.BackgroundColor = System.Drawing.Color.DarkBlue;
            this.btnCancelar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCancelar.BorderRadius = 10;
            this.btnCancelar.BorderSize = 0;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(458, 160);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(86, 33);
            this.btnCancelar.TabIndex = 18;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextColor = System.Drawing.Color.White;
            this.btnCancelar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.DarkGreen;
            this.btnSalvar.BackgroundColor = System.Drawing.Color.DarkGreen;
            this.btnSalvar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSalvar.BorderRadius = 10;
            this.btnSalvar.BorderSize = 0;
            this.btnSalvar.FlatAppearance.BorderSize = 0;
            this.btnSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalvar.ForeColor = System.Drawing.Color.White;
            this.btnSalvar.Location = new System.Drawing.Point(366, 160);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(86, 33);
            this.btnSalvar.TabIndex = 19;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.TextColor = System.Drawing.Color.White;
            this.btnSalvar.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.btnSalvar.UseVisualStyleBackColor = false;
            // 
            // txtAbrev
            // 
            this.txtAbrev.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.txtAbrev.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtAbrev.BorderRadius = 10;
            this.txtAbrev.BorderSize = 1;
            this.txtAbrev.Location = new System.Drawing.Point(359, 89);
            this.txtAbrev.Margin = new System.Windows.Forms.Padding(4);
            this.txtAbrev.Multiline = false;
            this.txtAbrev.Name = "txtAbrev";
            this.txtAbrev.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtAbrev.PasswordChar = false;
            this.txtAbrev.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtAbrev.PlaceholderText = "Abreviatura";
            this.txtAbrev.Size = new System.Drawing.Size(185, 28);
            this.txtAbrev.TabIndex = 2;
            this.txtAbrev.Texts = "";
            this.txtAbrev.UnderlinedStyle = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(361, 72);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 13);
            this.label8.TabIndex = 12;
            this.label8.Text = "Abreviatura";
            // 
            // txtDesc
            // 
            this.txtDesc.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.txtDesc.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtDesc.BorderRadius = 10;
            this.txtDesc.BorderSize = 1;
            this.txtDesc.Location = new System.Drawing.Point(16, 89);
            this.txtDesc.Margin = new System.Windows.Forms.Padding(4);
            this.txtDesc.Multiline = false;
            this.txtDesc.Name = "txtDesc";
            this.txtDesc.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtDesc.PasswordChar = false;
            this.txtDesc.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtDesc.PlaceholderText = "Descrição";
            this.txtDesc.Size = new System.Drawing.Size(335, 28);
            this.txtDesc.TabIndex = 1;
            this.txtDesc.Texts = "";
            this.txtDesc.UnderlinedStyle = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(13, 72);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(55, 13);
            this.label13.TabIndex = 2;
            this.label13.Text = "Descrição";
            // 
            // txtCod
            // 
            this.txtCod.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.txtCod.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtCod.BorderRadius = 10;
            this.txtCod.BorderSize = 1;
            this.txtCod.Location = new System.Drawing.Point(16, 30);
            this.txtCod.Margin = new System.Windows.Forms.Padding(4);
            this.txtCod.Multiline = false;
            this.txtCod.Name = "txtCod";
            this.txtCod.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtCod.PasswordChar = false;
            this.txtCod.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtCod.PlaceholderText = "Código";
            this.txtCod.Size = new System.Drawing.Size(85, 28);
            this.txtCod.TabIndex = 0;
            this.txtCod.TabStop = false;
            this.txtCod.Texts = "";
            this.txtCod.UnderlinedStyle = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(13, 13);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(40, 13);
            this.label14.TabIndex = 0;
            this.label14.Text = "Código";
            // 
            // frmUnidadeMedida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 226);
            this.Controls.Add(this.panel2);
            this.Name = "frmUnidadeMedida";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cadastro Unidade Medida";
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private Classes.MFButton btnCancelar;
        private Classes.MFButton btnSalvar;
        private A_Forms_Personalizados.MFTextBoxRounded txtAbrev;
        private System.Windows.Forms.Label label8;
        private A_Forms_Personalizados.MFTextBoxRounded txtDesc;
        private System.Windows.Forms.Label label13;
        private A_Forms_Personalizados.MFTextBoxRounded txtCod;
        private System.Windows.Forms.Label label14;
    }
}
namespace F_Aplicacao
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.lblesqueci = new System.Windows.Forms.Label();
            this.lbltroca = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnSair = new F_Aplicacao.Classes.MFButton();
            this.btnEntrar = new F_Aplicacao.Classes.MFButton();
            this.txtlogin = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.txtsenha = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.customTextBox1 = new F_Aplicacao.Forms.Forms_Exec.CustomTextBox();
            this.mfTextBoxRounded1 = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.mfTextBoxRounded2 = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.mfTextBoxRounded3 = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblesqueci
            // 
            this.lblesqueci.AutoSize = true;
            this.lblesqueci.BackColor = System.Drawing.Color.Transparent;
            this.lblesqueci.Font = new System.Drawing.Font("Leelawadee UI Semilight", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblesqueci.ForeColor = System.Drawing.Color.Blue;
            this.lblesqueci.Location = new System.Drawing.Point(561, 244);
            this.lblesqueci.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblesqueci.Name = "lblesqueci";
            this.lblesqueci.Size = new System.Drawing.Size(128, 17);
            this.lblesqueci.TabIndex = 6;
            this.lblesqueci.Text = "Esqueci Minha Senha";
            // 
            // lbltroca
            // 
            this.lbltroca.AutoSize = true;
            this.lbltroca.BackColor = System.Drawing.Color.Transparent;
            this.lbltroca.Font = new System.Drawing.Font("Leelawadee UI Semilight", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltroca.ForeColor = System.Drawing.Color.Blue;
            this.lbltroca.Location = new System.Drawing.Point(453, 244);
            this.lbltroca.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbltroca.Name = "lbltroca";
            this.lbltroca.Size = new System.Drawing.Size(82, 17);
            this.lbltroca.TabIndex = 5;
            this.lbltroca.Text = "Trocar Senha";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.label5.Location = new System.Drawing.Point(506, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(159, 21);
            this.label5.TabIndex = 35;
            this.label5.Text = "Informe seus dados";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::F_Aplicacao.Properties.Resources.iconeLogin;
            this.pictureBox2.Location = new System.Drawing.Point(542, 38);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(88, 73);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 34;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-10, -66);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(442, 624);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 33;
            this.pictureBox1.TabStop = false;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnSair.BackgroundColor = System.Drawing.Color.MediumSeaGreen;
            this.btnSair.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSair.BorderRadius = 20;
            this.btnSair.BorderSize = 0;
            this.btnSair.FlatAppearance.BorderSize = 0;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Font = new System.Drawing.Font("Montserrat", 12F);
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Location = new System.Drawing.Point(590, 274);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(112, 41);
            this.btnSair.TabIndex = 4;
            this.btnSair.Text = "Sair";
            this.btnSair.TextColor = System.Drawing.Color.White;
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnEntrar
            // 
            this.btnEntrar.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnEntrar.BackgroundColor = System.Drawing.Color.MediumSeaGreen;
            this.btnEntrar.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnEntrar.BorderRadius = 20;
            this.btnEntrar.BorderSize = 0;
            this.btnEntrar.FlatAppearance.BorderSize = 0;
            this.btnEntrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEntrar.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEntrar.ForeColor = System.Drawing.Color.White;
            this.btnEntrar.Location = new System.Drawing.Point(456, 274);
            this.btnEntrar.Name = "btnEntrar";
            this.btnEntrar.Size = new System.Drawing.Size(112, 41);
            this.btnEntrar.TabIndex = 3;
            this.btnEntrar.Text = "Entrar";
            this.btnEntrar.TextColor = System.Drawing.Color.White;
            this.btnEntrar.UseVisualStyleBackColor = false;
            this.btnEntrar.Click += new System.EventHandler(this.btnEntrar_Click);
            // 
            // txtlogin
            // 
            this.txtlogin.BorderColor = System.Drawing.Color.DimGray;
            this.txtlogin.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtlogin.BorderRadius = 10;
            this.txtlogin.BorderSize = 1;
            this.txtlogin.Location = new System.Drawing.Point(456, 150);
            this.txtlogin.Margin = new System.Windows.Forms.Padding(4);
            this.txtlogin.Multiline = false;
            this.txtlogin.Name = "txtlogin";
            this.txtlogin.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtlogin.PasswordChar = false;
            this.txtlogin.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtlogin.PlaceholderText = "Usuário";
            this.txtlogin.Size = new System.Drawing.Size(250, 36);
            this.txtlogin.TabIndex = 1;
            this.txtlogin.Texts = "";
            this.txtlogin.UnderlinedStyle = false;
            // 
            // txtsenha
            // 
            this.txtsenha.BorderColor = System.Drawing.Color.DimGray;
            this.txtsenha.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtsenha.BorderRadius = 10;
            this.txtsenha.BorderSize = 1;
            this.txtsenha.Location = new System.Drawing.Point(456, 194);
            this.txtsenha.Margin = new System.Windows.Forms.Padding(4);
            this.txtsenha.Multiline = false;
            this.txtsenha.Name = "txtsenha";
            this.txtsenha.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtsenha.PasswordChar = true;
            this.txtsenha.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtsenha.PlaceholderText = "Senha";
            this.txtsenha.Size = new System.Drawing.Size(250, 36);
            this.txtsenha.TabIndex = 2;
            this.txtsenha.Texts = "";
            this.txtsenha.UnderlinedStyle = false;
            this.txtsenha.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsenha_KeyDown);
            // 
            // customTextBox1
            // 
            this.customTextBox1.custonText = "Label";
            this.customTextBox1.Location = new System.Drawing.Point(0, 0);
            this.customTextBox1.Name = "customTextBox1";
            this.customTextBox1.Password = false;
            this.customTextBox1.Size = new System.Drawing.Size(203, 60);
            this.customTextBox1.TabIndex = 0;
            // 
            // mfTextBoxRounded1
            // 
            this.mfTextBoxRounded1.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.mfTextBoxRounded1.BorderFocusColor = System.Drawing.Color.HotPink;
            this.mfTextBoxRounded1.BorderRadius = 15;
            this.mfTextBoxRounded1.BorderSize = 1;
            this.mfTextBoxRounded1.Location = new System.Drawing.Point(86, 129);
            this.mfTextBoxRounded1.Margin = new System.Windows.Forms.Padding(4);
            this.mfTextBoxRounded1.Multiline = false;
            this.mfTextBoxRounded1.Name = "mfTextBoxRounded1";
            this.mfTextBoxRounded1.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.mfTextBoxRounded1.PasswordChar = false;
            this.mfTextBoxRounded1.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.mfTextBoxRounded1.PlaceholderText = "";
            this.mfTextBoxRounded1.Size = new System.Drawing.Size(250, 28);
            this.mfTextBoxRounded1.TabIndex = 38;
            this.mfTextBoxRounded1.Texts = "";
            this.mfTextBoxRounded1.UnderlinedStyle = false;
            // 
            // mfTextBoxRounded2
            // 
            this.mfTextBoxRounded2.BorderColor = System.Drawing.Color.MediumSlateBlue;
            this.mfTextBoxRounded2.BorderFocusColor = System.Drawing.Color.HotPink;
            this.mfTextBoxRounded2.BorderRadius = 0;
            this.mfTextBoxRounded2.BorderSize = 2;
            this.mfTextBoxRounded2.Location = new System.Drawing.Point(86, 76);
            this.mfTextBoxRounded2.Margin = new System.Windows.Forms.Padding(4);
            this.mfTextBoxRounded2.Multiline = false;
            this.mfTextBoxRounded2.Name = "mfTextBoxRounded2";
            this.mfTextBoxRounded2.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.mfTextBoxRounded2.PasswordChar = false;
            this.mfTextBoxRounded2.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.mfTextBoxRounded2.PlaceholderText = "";
            this.mfTextBoxRounded2.Size = new System.Drawing.Size(250, 28);
            this.mfTextBoxRounded2.TabIndex = 39;
            this.mfTextBoxRounded2.Texts = "";
            this.mfTextBoxRounded2.UnderlinedStyle = false;
            // 
            // mfTextBoxRounded3
            // 
            this.mfTextBoxRounded3.BorderColor = System.Drawing.Color.Red;
            this.mfTextBoxRounded3.BorderFocusColor = System.Drawing.Color.HotPink;
            this.mfTextBoxRounded3.BorderRadius = 10;
            this.mfTextBoxRounded3.BorderSize = 3;
            this.mfTextBoxRounded3.Location = new System.Drawing.Point(86, 177);
            this.mfTextBoxRounded3.Margin = new System.Windows.Forms.Padding(4);
            this.mfTextBoxRounded3.Multiline = false;
            this.mfTextBoxRounded3.Name = "mfTextBoxRounded3";
            this.mfTextBoxRounded3.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.mfTextBoxRounded3.PasswordChar = false;
            this.mfTextBoxRounded3.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.mfTextBoxRounded3.PlaceholderText = "";
            this.mfTextBoxRounded3.Size = new System.Drawing.Size(250, 28);
            this.mfTextBoxRounded3.TabIndex = 40;
            this.mfTextBoxRounded3.Texts = "";
            this.mfTextBoxRounded3.UnderlinedStyle = false;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(733, 486);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnEntrar);
            this.Controls.Add(this.txtlogin);
            this.Controls.Add(this.txtsenha);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblesqueci);
            this.Controls.Add(this.lbltroca);
            this.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "frmLogin";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        internal System.Windows.Forms.Label lblesqueci;
        internal System.Windows.Forms.Label lbltroca;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label5;
        private Forms.Forms_Exec.CustomTextBox customTextBox1;
        private Forms.A_Forms_Personalizados.MFTextBoxRounded mfTextBoxRounded1;
        private Forms.A_Forms_Personalizados.MFTextBoxRounded mfTextBoxRounded2;
        private Forms.A_Forms_Personalizados.MFTextBoxRounded mfTextBoxRounded3;
        private Forms.A_Forms_Personalizados.MFTextBoxRounded txtsenha;
        private Forms.A_Forms_Personalizados.MFTextBoxRounded txtlogin;
        private Classes.MFButton btnEntrar;
        private Classes.MFButton btnSair;
    }
}
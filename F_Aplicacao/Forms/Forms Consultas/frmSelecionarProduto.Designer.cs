namespace F_Aplicacao.Forms.Forms_Consultas
{
    partial class frmSelecionarProduto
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
            F_Aplicacao.Classes.MFButton btnPesquisar;
            this.pnlControles = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtPesquisa = new F_Aplicacao.Forms.A_Forms_Personalizados.MFTextBoxRounded();
            this.lblPesquisa = new System.Windows.Forms.Label();
            this.btnSair = new FontAwesome.Sharp.IconButton();
            this.btnExcluir = new FontAwesome.Sharp.IconButton();
            this.btnAlterar = new FontAwesome.Sharp.IconButton();
            this.btnNovo = new FontAwesome.Sharp.IconButton();
            btnPesquisar = new F_Aplicacao.Classes.MFButton();
            this.pnlControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlControles
            // 
            this.pnlControles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlControles.Controls.Add(this.btnSair);
            this.pnlControles.Controls.Add(this.btnExcluir);
            this.pnlControles.Controls.Add(this.btnAlterar);
            this.pnlControles.Controls.Add(this.btnNovo);
            this.pnlControles.Location = new System.Drawing.Point(16, 72);
            this.pnlControles.Name = "pnlControles";
            this.pnlControles.Size = new System.Drawing.Size(32, 434);
            this.pnlControles.TabIndex = 30;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(54, 71);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(772, 435);
            this.dataGridView1.TabIndex = 29;
            // 
            // btnPesquisar
            // 
            btnPesquisar.BackColor = System.Drawing.Color.White;
            btnPesquisar.BackgroundColor = System.Drawing.Color.White;
            btnPesquisar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            btnPesquisar.BorderRadius = 10;
            btnPesquisar.BorderSize = 1;
            btnPesquisar.FlatAppearance.BorderSize = 0;
            btnPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnPesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnPesquisar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            btnPesquisar.Location = new System.Drawing.Point(716, 33);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new System.Drawing.Size(110, 32);
            btnPesquisar.TabIndex = 28;
            btnPesquisar.Text = "          Pesquisar  ";
            btnPesquisar.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            btnPesquisar.UseVisualStyleBackColor = false;
            // 
            // txtPesquisa
            // 
            this.txtPesquisa.BackColor = System.Drawing.SystemColors.Window;
            this.txtPesquisa.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(102)))), ((int)(((byte)(244)))));
            this.txtPesquisa.BorderFocusColor = System.Drawing.Color.LightGreen;
            this.txtPesquisa.BorderRadius = 10;
            this.txtPesquisa.BorderSize = 1;
            this.txtPesquisa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesquisa.Location = new System.Drawing.Point(13, 33);
            this.txtPesquisa.Margin = new System.Windows.Forms.Padding(4);
            this.txtPesquisa.Multiline = false;
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Padding = new System.Windows.Forms.Padding(10, 7, 10, 7);
            this.txtPesquisa.PasswordChar = false;
            this.txtPesquisa.PlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPesquisa.PlaceholderText = "Informe o código ou descrição";
            this.txtPesquisa.Size = new System.Drawing.Size(696, 32);
            this.txtPesquisa.TabIndex = 27;
            this.txtPesquisa.Texts = "";
            this.txtPesquisa.UnderlinedStyle = true;
            // 
            // lblPesquisa
            // 
            this.lblPesquisa.AutoSize = true;
            this.lblPesquisa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesquisa.Location = new System.Drawing.Point(12, 8);
            this.lblPesquisa.Name = "lblPesquisa";
            this.lblPesquisa.Size = new System.Drawing.Size(70, 21);
            this.lblPesquisa.TabIndex = 26;
            this.lblPesquisa.Text = "Pesquisa";
            // 
            // btnSair
            // 
            this.btnSair.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSair.FlatAppearance.BorderSize = 0;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.IconChar = FontAwesome.Sharp.IconChar.ArrowRightFromBracket;
            this.btnSair.IconColor = System.Drawing.Color.Black;
            this.btnSair.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSair.IconSize = 22;
            this.btnSair.Location = new System.Drawing.Point(0, 84);
            this.btnSair.Margin = new System.Windows.Forms.Padding(0);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(28, 28);
            this.btnSair.TabIndex = 31;
            this.btnSair.UseVisualStyleBackColor = true;
            // 
            // btnExcluir
            // 
            this.btnExcluir.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnExcluir.FlatAppearance.BorderSize = 0;
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.IconChar = FontAwesome.Sharp.IconChar.TrashAlt;
            this.btnExcluir.IconColor = System.Drawing.Color.Red;
            this.btnExcluir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnExcluir.IconSize = 22;
            this.btnExcluir.Location = new System.Drawing.Point(0, 56);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(0);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(28, 28);
            this.btnExcluir.TabIndex = 29;
            this.btnExcluir.UseVisualStyleBackColor = true;
            // 
            // btnAlterar
            // 
            this.btnAlterar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAlterar.FlatAppearance.BorderSize = 0;
            this.btnAlterar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterar.IconChar = FontAwesome.Sharp.IconChar.PencilAlt;
            this.btnAlterar.IconColor = System.Drawing.Color.Blue;
            this.btnAlterar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAlterar.IconSize = 22;
            this.btnAlterar.Location = new System.Drawing.Point(0, 28);
            this.btnAlterar.Margin = new System.Windows.Forms.Padding(0);
            this.btnAlterar.Name = "btnAlterar";
            this.btnAlterar.Size = new System.Drawing.Size(28, 28);
            this.btnAlterar.TabIndex = 30;
            this.btnAlterar.UseVisualStyleBackColor = true;
            // 
            // btnNovo
            // 
            this.btnNovo.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNovo.FlatAppearance.BorderSize = 0;
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.IconChar = FontAwesome.Sharp.IconChar.File;
            this.btnNovo.IconColor = System.Drawing.Color.DarkGreen;
            this.btnNovo.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNovo.IconSize = 22;
            this.btnNovo.Location = new System.Drawing.Point(0, 0);
            this.btnNovo.Margin = new System.Windows.Forms.Padding(0);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(28, 28);
            this.btnNovo.TabIndex = 25;
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            // 
            // frmSelecionarProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(838, 515);
            this.Controls.Add(this.pnlControles);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(btnPesquisar);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.lblPesquisa);
            this.Name = "frmSelecionarProduto";
            this.Text = "frmSelecionarProduto";
            this.pnlControles.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlControles;
        private FontAwesome.Sharp.IconButton btnSair;
        private FontAwesome.Sharp.IconButton btnExcluir;
        private FontAwesome.Sharp.IconButton btnAlterar;
        private FontAwesome.Sharp.IconButton btnNovo;
        private System.Windows.Forms.DataGridView dataGridView1;
        private A_Forms_Personalizados.MFTextBoxRounded txtPesquisa;
        private System.Windows.Forms.Label lblPesquisa;
    }
}
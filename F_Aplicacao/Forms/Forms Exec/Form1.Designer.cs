namespace F_Aplicacao.Forms.Forms_Exec
{
    partial class Form1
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
            F_Aplicacao.Classes.MFButton mfButton2;
            F_Aplicacao.Classes.MFButton mfButton1;
            this.iconButton2 = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.iconButton3 = new FontAwesome.Sharp.IconButton();
            mfButton2 = new F_Aplicacao.Classes.MFButton();
            mfButton1 = new F_Aplicacao.Classes.MFButton();
            this.SuspendLayout();
            // 
            // iconButton2
            // 
            this.iconButton2.FlatAppearance.BorderSize = 0;
            this.iconButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton2.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.iconButton2.IconColor = System.Drawing.Color.Green;
            this.iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton2.IconSize = 30;
            this.iconButton2.Location = new System.Drawing.Point(284, 214);
            this.iconButton2.Name = "iconButton2";
            this.iconButton2.Size = new System.Drawing.Size(35, 23);
            this.iconButton2.TabIndex = 10;
            this.iconButton2.UseVisualStyleBackColor = true;
            // 
            // iconButton1
            // 
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.TimesRectangle;
            this.iconButton1.IconColor = System.Drawing.Color.Blue;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 30;
            this.iconButton1.Location = new System.Drawing.Point(416, 214);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(35, 23);
            this.iconButton1.TabIndex = 8;
            this.iconButton1.UseVisualStyleBackColor = true;
            // 
            // mfButton2
            // 
            mfButton2.BackColor = System.Drawing.Color.White;
            mfButton2.BackgroundColor = System.Drawing.Color.White;
            mfButton2.BorderColor = System.Drawing.Color.Green;
            mfButton2.BorderRadius = 20;
            mfButton2.BorderSize = 1;
            mfButton2.FlatAppearance.BorderSize = 0;
            mfButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            mfButton2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            mfButton2.ForeColor = System.Drawing.Color.Green;
            mfButton2.Location = new System.Drawing.Point(271, 205);
            mfButton2.Name = "mfButton2";
            mfButton2.Size = new System.Drawing.Size(126, 40);
            mfButton2.TabIndex = 9;
            mfButton2.Text = "               Salvar";
            mfButton2.TextColor = System.Drawing.Color.Green;
            mfButton2.UseVisualStyleBackColor = false;
            // 
            // mfButton1
            // 
            mfButton1.BackColor = System.Drawing.Color.White;
            mfButton1.BackgroundColor = System.Drawing.Color.White;
            mfButton1.BorderColor = System.Drawing.Color.Blue;
            mfButton1.BorderRadius = 20;
            mfButton1.BorderSize = 1;
            mfButton1.FlatAppearance.BorderSize = 0;
            mfButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            mfButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            mfButton1.ForeColor = System.Drawing.Color.Blue;
            mfButton1.Location = new System.Drawing.Point(403, 205);
            mfButton1.Name = "mfButton1";
            mfButton1.Size = new System.Drawing.Size(126, 40);
            mfButton1.TabIndex = 7;
            mfButton1.Text = "               Cancelar";
            mfButton1.TextColor = System.Drawing.Color.Blue;
            mfButton1.UseVisualStyleBackColor = false;
            // 
            // iconButton3
            // 
            this.iconButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton3.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconButton3.IconColor = System.Drawing.Color.Black;
            this.iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton3.Location = new System.Drawing.Point(111, 63);
            this.iconButton3.Name = "iconButton3";
            this.iconButton3.Size = new System.Drawing.Size(75, 23);
            this.iconButton3.TabIndex = 11;
            this.iconButton3.Text = "iconButton3";
            this.iconButton3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.iconButton3);
            this.Controls.Add(this.iconButton2);
            this.Controls.Add(mfButton2);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(mfButton1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton iconButton2;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton3;
    }
}
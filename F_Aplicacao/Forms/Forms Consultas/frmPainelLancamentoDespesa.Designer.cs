namespace F_Aplicacao
{
    partial class frmPainelLancamentoDespesa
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCodLanc = new System.Windows.Forms.TextBox();
            this.txtCodComp = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCodCat = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCodDesp = new System.Windows.Forms.TextBox();
            this.lblDespesa = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbTipoPagto = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbPagamento = new System.Windows.Forms.ComboBox();
            this.lblPagto = new System.Windows.Forms.Label();
            this.cmbRecorrencia = new System.Windows.Forms.ComboBox();
            this.Label10 = new System.Windows.Forms.Label();
            this.txtCodPagto = new System.Windows.Forms.TextBox();
            this.lblDataPagto = new System.Windows.Forms.Label();
            this.txtDataIniDesp = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDataFimDesp = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDataFimVenc = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtDataIniVenc = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDataFimPagto = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtDataIniPagto = new System.Windows.Forms.TextBox();
            this.gbxCodigos = new System.Windows.Forms.GroupBox();
            this.gbxDatas = new System.Windows.Forms.GroupBox();
            this.cmbAno = new System.Windows.Forms.ComboBox();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbMesVenc = new System.Windows.Forms.ComboBox();
            this.lblVenc = new System.Windows.Forms.Label();
            this.cmbMesDesp = new System.Windows.Forms.ComboBox();
            this.lblMesDesp = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDetDesp = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtDescDesp = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtDescCat = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cmbComprador = new System.Windows.Forms.ComboBox();
            this.cmbFormaPagto = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkFaturaCartao = new System.Windows.Forms.CheckBox();
            this.txtContasPagar = new System.Windows.Forms.TextBox();
            this.lblValorTotal = new System.Windows.Forms.Label();
            this.btnnovo = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.txtTotalDesc = new System.Windows.Forms.TextBox();
            this.lblDescontos = new System.Windows.Forms.Label();
            this.txtTotalJuros = new System.Windows.Forms.TextBox();
            this.lblJuros = new System.Windows.Forms.Label();
            this.txtValTotDesp = new System.Windows.Forms.TextBox();
            this.lblTotalDesp = new System.Windows.Forms.Label();
            this.btnExcel = new System.Windows.Forms.Button();
            this.gbxCodigos.SuspendLayout();
            this.gbxDatas.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // txtCodLanc
            // 
            this.txtCodLanc.Location = new System.Drawing.Point(8, 42);
            this.txtCodLanc.Name = "txtCodLanc";
            this.txtCodLanc.Size = new System.Drawing.Size(66, 22);
            this.txtCodLanc.TabIndex = 1;
            this.txtCodLanc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodLanc_KeyPress);
            // 
            // txtCodComp
            // 
            this.txtCodComp.Location = new System.Drawing.Point(80, 42);
            this.txtCodComp.Name = "txtCodComp";
            this.txtCodComp.Size = new System.Drawing.Size(78, 22);
            this.txtCodComp.TabIndex = 2;
            this.txtCodComp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodComp_KeyPress);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(79, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Comprador";
            // 
            // txtCodCat
            // 
            this.txtCodCat.Location = new System.Drawing.Point(164, 42);
            this.txtCodCat.Name = "txtCodCat";
            this.txtCodCat.Size = new System.Drawing.Size(70, 22);
            this.txtCodCat.TabIndex = 3;
            this.txtCodCat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodCat_KeyPress);
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(161, 17);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Categoria";
            // 
            // txtCodDesp
            // 
            this.txtCodDesp.Location = new System.Drawing.Point(240, 42);
            this.txtCodDesp.Name = "txtCodDesp";
            this.txtCodDesp.Size = new System.Drawing.Size(66, 22);
            this.txtCodDesp.TabIndex = 4;
            this.txtCodDesp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodDesp_KeyPress);
            // 
            // lblDespesa
            // 
            this.lblDespesa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDespesa.Location = new System.Drawing.Point(237, 17);
            this.lblDespesa.Name = "lblDespesa";
            this.lblDespesa.Size = new System.Drawing.Size(69, 16);
            this.lblDespesa.TabIndex = 6;
            this.lblDespesa.Text = "Despesa";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(309, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Forma Pagto.";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbTipoPagto
            // 
            this.cmbTipoPagto.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbTipoPagto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoPagto.Enabled = false;
            this.cmbTipoPagto.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbTipoPagto.FormattingEnabled = true;
            this.cmbTipoPagto.Items.AddRange(new object[] {
            "Não",
            "Sim",
            "Todos"});
            this.cmbTipoPagto.Location = new System.Drawing.Point(174, 40);
            this.cmbTipoPagto.Name = "cmbTipoPagto";
            this.cmbTipoPagto.Size = new System.Drawing.Size(140, 24);
            this.cmbTipoPagto.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(170, 17);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(137, 19);
            this.label11.TabIndex = 109;
            this.label11.Text = "Listar Pagto Cartão";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbPagamento
            // 
            this.cmbPagamento.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbPagamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPagamento.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbPagamento.FormattingEnabled = true;
            this.cmbPagamento.Items.AddRange(new object[] {
            "Não",
            "Sim",
            "Todos"});
            this.cmbPagamento.Location = new System.Drawing.Point(11, 40);
            this.cmbPagamento.Name = "cmbPagamento";
            this.cmbPagamento.Size = new System.Drawing.Size(77, 24);
            this.cmbPagamento.TabIndex = 6;
            this.cmbPagamento.SelectedIndexChanged += new System.EventHandler(this.cmbPagamento_SelectedIndexChanged);
            // 
            // lblPagto
            // 
            this.lblPagto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagto.Location = new System.Drawing.Point(8, 17);
            this.lblPagto.Name = "lblPagto";
            this.lblPagto.Size = new System.Drawing.Size(80, 19);
            this.lblPagto.TabIndex = 105;
            this.lblPagto.Text = "Pago";
            this.lblPagto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbRecorrencia
            // 
            this.cmbRecorrencia.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbRecorrencia.DisplayMember = "Nom_Comp";
            this.cmbRecorrencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRecorrencia.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbRecorrencia.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbRecorrencia.FormattingEnabled = true;
            this.cmbRecorrencia.Items.AddRange(new object[] {
            "Não",
            "Sim"});
            this.cmbRecorrencia.Location = new System.Drawing.Point(94, 40);
            this.cmbRecorrencia.MaxDropDownItems = 20;
            this.cmbRecorrencia.Name = "cmbRecorrencia";
            this.cmbRecorrencia.Size = new System.Drawing.Size(74, 24);
            this.cmbRecorrencia.TabIndex = 7;
            this.cmbRecorrencia.ValueMember = "Nom_Comp";
            // 
            // Label10
            // 
            this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label10.Location = new System.Drawing.Point(91, 17);
            this.Label10.Name = "Label10";
            this.Label10.Size = new System.Drawing.Size(77, 19);
            this.Label10.TabIndex = 107;
            this.Label10.Text = "Recorrente";
            this.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCodPagto
            // 
            this.txtCodPagto.Location = new System.Drawing.Point(312, 42);
            this.txtCodPagto.Name = "txtCodPagto";
            this.txtCodPagto.Size = new System.Drawing.Size(98, 22);
            this.txtCodPagto.TabIndex = 5;
            this.txtCodPagto.TextChanged += new System.EventHandler(this.txtCodPagto_TextChanged);
            this.txtCodPagto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCodPagto_KeyPress);
            // 
            // lblDataPagto
            // 
            this.lblDataPagto.AutoSize = true;
            this.lblDataPagto.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDataPagto.Location = new System.Drawing.Point(6, 17);
            this.lblDataPagto.Name = "lblDataPagto";
            this.lblDataPagto.Size = new System.Drawing.Size(101, 16);
            this.lblDataPagto.TabIndex = 114;
            this.lblDataPagto.Text = "Inicial Despesa";
            this.lblDataPagto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDataIniDesp
            // 
            this.txtDataIniDesp.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtDataIniDesp.Location = new System.Drawing.Point(8, 42);
            this.txtDataIniDesp.Name = "txtDataIniDesp";
            this.txtDataIniDesp.Size = new System.Drawing.Size(107, 22);
            this.txtDataIniDesp.TabIndex = 11;
            this.txtDataIniDesp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataIniDesp_KeyPress);
            this.txtDataIniDesp.Leave += new System.EventHandler(this.txtDataIniDesp_Leave);
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(118, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 16);
            this.label7.TabIndex = 116;
            this.label7.Text = "Final Despesa";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDataFimDesp
            // 
            this.txtDataFimDesp.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtDataFimDesp.Location = new System.Drawing.Point(121, 42);
            this.txtDataFimDesp.Name = "txtDataFimDesp";
            this.txtDataFimDesp.Size = new System.Drawing.Size(107, 22);
            this.txtDataFimDesp.TabIndex = 12;
            this.txtDataFimDesp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataFimDesp_KeyPress);
            this.txtDataFimDesp.Leave += new System.EventHandler(this.txtDataFimDesp_Leave);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(344, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(111, 16);
            this.label8.TabIndex = 120;
            this.label8.Text = "Final Vencimento";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDataFimVenc
            // 
            this.txtDataFimVenc.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtDataFimVenc.Location = new System.Drawing.Point(347, 42);
            this.txtDataFimVenc.Name = "txtDataFimVenc";
            this.txtDataFimVenc.Size = new System.Drawing.Size(107, 22);
            this.txtDataFimVenc.TabIndex = 14;
            this.txtDataFimVenc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataFimVenc_KeyPress);
            this.txtDataFimVenc.Leave += new System.EventHandler(this.txtDataFimVenc_Leave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(231, 17);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(116, 16);
            this.label9.TabIndex = 118;
            this.label9.Text = "Inicial Vencimento";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDataIniVenc
            // 
            this.txtDataIniVenc.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtDataIniVenc.Location = new System.Drawing.Point(234, 42);
            this.txtDataIniVenc.Name = "txtDataIniVenc";
            this.txtDataIniVenc.Size = new System.Drawing.Size(107, 22);
            this.txtDataIniVenc.TabIndex = 13;
            this.txtDataIniVenc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataIniVenc_KeyPress);
            this.txtDataIniVenc.Leave += new System.EventHandler(this.txtDataIniVenc_Leave);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(570, 17);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(110, 16);
            this.label12.TabIndex = 124;
            this.label12.Text = "Final Pagamento";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDataFimPagto
            // 
            this.txtDataFimPagto.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtDataFimPagto.Location = new System.Drawing.Point(573, 42);
            this.txtDataFimPagto.Name = "txtDataFimPagto";
            this.txtDataFimPagto.Size = new System.Drawing.Size(107, 22);
            this.txtDataFimPagto.TabIndex = 16;
            this.txtDataFimPagto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataFimPagto_KeyPress);
            this.txtDataFimPagto.Leave += new System.EventHandler(this.txtDataFimPagto_Leave);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(457, 17);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(115, 16);
            this.label13.TabIndex = 122;
            this.label13.Text = "Inicial Pagamento";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDataIniPagto
            // 
            this.txtDataIniPagto.BackColor = System.Drawing.SystemColors.HighlightText;
            this.txtDataIniPagto.Location = new System.Drawing.Point(460, 42);
            this.txtDataIniPagto.Name = "txtDataIniPagto";
            this.txtDataIniPagto.Size = new System.Drawing.Size(107, 22);
            this.txtDataIniPagto.TabIndex = 15;
            this.txtDataIniPagto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDataIniPagto_KeyPress);
            this.txtDataIniPagto.Leave += new System.EventHandler(this.txtDataIniPagto_Leave);
            // 
            // gbxCodigos
            // 
            this.gbxCodigos.Controls.Add(this.txtCodLanc);
            this.gbxCodigos.Controls.Add(this.label1);
            this.gbxCodigos.Controls.Add(this.label2);
            this.gbxCodigos.Controls.Add(this.txtCodPagto);
            this.gbxCodigos.Controls.Add(this.txtCodComp);
            this.gbxCodigos.Controls.Add(this.label3);
            this.gbxCodigos.Controls.Add(this.txtCodCat);
            this.gbxCodigos.Controls.Add(this.lblDespesa);
            this.gbxCodigos.Controls.Add(this.txtCodDesp);
            this.gbxCodigos.Controls.Add(this.label5);
            this.gbxCodigos.Location = new System.Drawing.Point(11, 16);
            this.gbxCodigos.Name = "gbxCodigos";
            this.gbxCodigos.Size = new System.Drawing.Size(430, 80);
            this.gbxCodigos.TabIndex = 125;
            this.gbxCodigos.TabStop = false;
            this.gbxCodigos.Text = "Códigos";
            // 
            // gbxDatas
            // 
            this.gbxDatas.Controls.Add(this.cmbAno);
            this.gbxDatas.Controls.Add(this.label18);
            this.gbxDatas.Controls.Add(this.cmbMesVenc);
            this.gbxDatas.Controls.Add(this.lblVenc);
            this.gbxDatas.Controls.Add(this.cmbMesDesp);
            this.gbxDatas.Controls.Add(this.lblMesDesp);
            this.gbxDatas.Controls.Add(this.lblDataPagto);
            this.gbxDatas.Controls.Add(this.txtDataIniDesp);
            this.gbxDatas.Controls.Add(this.label12);
            this.gbxDatas.Controls.Add(this.txtDataFimDesp);
            this.gbxDatas.Controls.Add(this.txtDataFimPagto);
            this.gbxDatas.Controls.Add(this.label7);
            this.gbxDatas.Controls.Add(this.label13);
            this.gbxDatas.Controls.Add(this.txtDataIniVenc);
            this.gbxDatas.Controls.Add(this.txtDataIniPagto);
            this.gbxDatas.Controls.Add(this.label9);
            this.gbxDatas.Controls.Add(this.label8);
            this.gbxDatas.Controls.Add(this.txtDataFimVenc);
            this.gbxDatas.Location = new System.Drawing.Point(11, 102);
            this.gbxDatas.Name = "gbxDatas";
            this.gbxDatas.Size = new System.Drawing.Size(1065, 80);
            this.gbxDatas.TabIndex = 126;
            this.gbxDatas.TabStop = false;
            this.gbxDatas.Text = "Datas";
            // 
            // cmbAno
            // 
            this.cmbAno.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbAno.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAno.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbAno.FormattingEnabled = true;
            this.cmbAno.Items.AddRange(new object[] {
            "",
            "2018",
            "2019",
            "2020",
            "2021",
            "2022",
            "2023",
            "2024",
            "2025",
            "2026",
            "2027",
            "2028",
            "2029",
            "2030",
            "2031",
            "2032",
            "2033",
            "2034"});
            this.cmbAno.Location = new System.Drawing.Point(687, 40);
            this.cmbAno.Margin = new System.Windows.Forms.Padding(4);
            this.cmbAno.Name = "cmbAno";
            this.cmbAno.Size = new System.Drawing.Size(88, 24);
            this.cmbAno.TabIndex = 129;
            // 
            // label18
            // 
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(687, 12);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(65, 26);
            this.label18.TabIndex = 130;
            this.label18.Text = "Ano";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbMesVenc
            // 
            this.cmbMesVenc.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbMesVenc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMesVenc.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbMesVenc.FormattingEnabled = true;
            this.cmbMesVenc.Items.AddRange(new object[] {
            "",
            "Janeiro",
            "Fevereiro",
            "Março",
            "Abril",
            "Maio",
            "Junho",
            "Julho",
            "Agosto",
            "Setembro",
            "Outubro",
            "Novembro",
            "Dezembro"});
            this.cmbMesVenc.Location = new System.Drawing.Point(912, 40);
            this.cmbMesVenc.Margin = new System.Windows.Forms.Padding(4);
            this.cmbMesVenc.Name = "cmbMesVenc";
            this.cmbMesVenc.Size = new System.Drawing.Size(121, 24);
            this.cmbMesVenc.TabIndex = 128;
            // 
            // lblVenc
            // 
            this.lblVenc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVenc.Location = new System.Drawing.Point(912, 12);
            this.lblVenc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVenc.Name = "lblVenc";
            this.lblVenc.Size = new System.Drawing.Size(121, 26);
            this.lblVenc.TabIndex = 129;
            this.lblVenc.Text = "Mês Vencimento";
            this.lblVenc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbMesDesp
            // 
            this.cmbMesDesp.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbMesDesp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMesDesp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbMesDesp.FormattingEnabled = true;
            this.cmbMesDesp.Items.AddRange(new object[] {
            "",
            "Janeiro",
            "Fevereiro",
            "Março",
            "Abril",
            "Maio",
            "Junho",
            "Julho",
            "Agosto",
            "Setembro",
            "Outubro",
            "Novembro",
            "Dezembro"});
            this.cmbMesDesp.Location = new System.Drawing.Point(783, 40);
            this.cmbMesDesp.Margin = new System.Windows.Forms.Padding(4);
            this.cmbMesDesp.Name = "cmbMesDesp";
            this.cmbMesDesp.Size = new System.Drawing.Size(121, 24);
            this.cmbMesDesp.TabIndex = 126;
            // 
            // lblMesDesp
            // 
            this.lblMesDesp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMesDesp.Location = new System.Drawing.Point(780, 12);
            this.lblMesDesp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMesDesp.Name = "lblMesDesp";
            this.lblMesDesp.Size = new System.Drawing.Size(93, 26);
            this.lblMesDesp.TabIndex = 127;
            this.lblMesDesp.Text = "Mês Despesa";
            this.lblMesDesp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtDetDesp);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.txtDescDesp);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txtDescCat);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Location = new System.Drawing.Point(11, 188);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(708, 80);
            this.groupBox1.TabIndex = 127;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Descrições";
            // 
            // txtDetDesp
            // 
            this.txtDetDesp.Location = new System.Drawing.Point(479, 42);
            this.txtDetDesp.Name = "txtDetDesp";
            this.txtDetDesp.Size = new System.Drawing.Size(219, 22);
            this.txtDetDesp.TabIndex = 19;
            // 
            // label17
            // 
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(476, 21);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(222, 19);
            this.label17.TabIndex = 115;
            this.label17.Text = "Detalhamento Despesa";
            // 
            // txtDescDesp
            // 
            this.txtDescDesp.Location = new System.Drawing.Point(244, 42);
            this.txtDescDesp.Name = "txtDescDesp";
            this.txtDescDesp.Size = new System.Drawing.Size(219, 22);
            this.txtDescDesp.TabIndex = 18;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(6, 17);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(67, 16);
            this.label15.TabIndex = 111;
            this.label15.Text = "Categoria";
            // 
            // txtDescCat
            // 
            this.txtDescCat.Location = new System.Drawing.Point(9, 42);
            this.txtDescCat.Name = "txtDescCat";
            this.txtDescCat.Size = new System.Drawing.Size(219, 22);
            this.txtDescCat.TabIndex = 17;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(241, 21);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(222, 19);
            this.label16.TabIndex = 113;
            this.label16.Text = "Despesa";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.cmbComprador);
            this.groupBox2.Controls.Add(this.cmbFormaPagto);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.cmbPagamento);
            this.groupBox2.Controls.Add(this.lblPagto);
            this.groupBox2.Controls.Add(this.cmbRecorrencia);
            this.groupBox2.Controls.Add(this.Label10);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.cmbTipoPagto);
            this.groupBox2.Location = new System.Drawing.Point(453, 16);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(623, 80);
            this.groupBox2.TabIndex = 128;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ComboBox";
            // 
            // cmbComprador
            // 
            this.cmbComprador.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbComprador.DisplayMember = "Nom_Comp";
            this.cmbComprador.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbComprador.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbComprador.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbComprador.FormattingEnabled = true;
            this.cmbComprador.Items.AddRange(new object[] {
            "Não",
            "Sim"});
            this.cmbComprador.Location = new System.Drawing.Point(320, 40);
            this.cmbComprador.MaxDropDownItems = 20;
            this.cmbComprador.Name = "cmbComprador";
            this.cmbComprador.Size = new System.Drawing.Size(95, 24);
            this.cmbComprador.TabIndex = 9;
            this.cmbComprador.ValueMember = "Nom_Comp";
            // 
            // cmbFormaPagto
            // 
            this.cmbFormaPagto.BackColor = System.Drawing.SystemColors.HighlightText;
            this.cmbFormaPagto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFormaPagto.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbFormaPagto.FormattingEnabled = true;
            this.cmbFormaPagto.Items.AddRange(new object[] {
            "Não",
            "Sim"});
            this.cmbFormaPagto.Location = new System.Drawing.Point(421, 40);
            this.cmbFormaPagto.Name = "cmbFormaPagto";
            this.cmbFormaPagto.Size = new System.Drawing.Size(196, 24);
            this.cmbFormaPagto.TabIndex = 10;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(418, 19);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 16);
            this.label14.TabIndex = 111;
            this.label14.Text = "Forma Pagto.";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(317, 19);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(76, 19);
            this.label6.TabIndex = 111;
            this.label6.Text = "Comprador";
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Image = global::F_Aplicacao.Properties.Resources.PPesquisa;
            this.btnPesquisar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPesquisar.Location = new System.Drawing.Point(844, 233);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(117, 33);
            this.btnPesquisar.TabIndex = 21;
            this.btnPesquisar.Text = "       &Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // dataGrid
            // 
            this.dataGrid.AllowUserToAddRows = false;
            this.dataGrid.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Gainsboro;
            this.dataGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGrid.BackgroundColor = System.Drawing.Color.White;
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(15, 294);
            this.dataGrid.MultiSelect = false;
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.ReadOnly = true;
            this.dataGrid.RowHeadersVisible = false;
            this.dataGrid.RowHeadersWidth = 20;
            this.dataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGrid.Size = new System.Drawing.Size(1087, 302);
            this.dataGrid.TabIndex = 22;
            this.dataGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGrid_CellDoubleClick);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Image = global::F_Aplicacao.Properties.Resources.Exclusao;
            this.btnLimpar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLimpar.Location = new System.Drawing.Point(728, 233);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(107, 33);
            this.btnLimpar.TabIndex = 22;
            this.btnLimpar.Text = "       &Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnExcel);
            this.groupBox3.Controls.Add(this.chkFaturaCartao);
            this.groupBox3.Controls.Add(this.gbxCodigos);
            this.groupBox3.Controls.Add(this.btnLimpar);
            this.groupBox3.Controls.Add(this.gbxDatas);
            this.groupBox3.Controls.Add(this.groupBox1);
            this.groupBox3.Controls.Add(this.btnPesquisar);
            this.groupBox3.Controls.Add(this.groupBox2);
            this.groupBox3.Location = new System.Drawing.Point(15, 7);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1087, 281);
            this.groupBox3.TabIndex = 129;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Filtros";
            // 
            // chkFaturaCartao
            // 
            this.chkFaturaCartao.AutoSize = true;
            this.chkFaturaCartao.Checked = true;
            this.chkFaturaCartao.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFaturaCartao.Location = new System.Drawing.Point(727, 192);
            this.chkFaturaCartao.Name = "chkFaturaCartao";
            this.chkFaturaCartao.Size = new System.Drawing.Size(108, 20);
            this.chkFaturaCartao.TabIndex = 20;
            this.chkFaturaCartao.Text = "Fatura Cartão";
            this.chkFaturaCartao.UseVisualStyleBackColor = true;
            // 
            // txtContasPagar
            // 
            this.txtContasPagar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtContasPagar.Cursor = System.Windows.Forms.Cursors.No;
            this.txtContasPagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContasPagar.ForeColor = System.Drawing.Color.Black;
            this.txtContasPagar.Location = new System.Drawing.Point(919, 624);
            this.txtContasPagar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtContasPagar.Multiline = true;
            this.txtContasPagar.Name = "txtContasPagar";
            this.txtContasPagar.ReadOnly = true;
            this.txtContasPagar.Size = new System.Drawing.Size(183, 31);
            this.txtContasPagar.TabIndex = 130;
            this.txtContasPagar.Text = "R$ 0,00";
            this.txtContasPagar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblValorTotal
            // 
            this.lblValorTotal.AutoSize = true;
            this.lblValorTotal.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblValorTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorTotal.ForeColor = System.Drawing.Color.Black;
            this.lblValorTotal.Location = new System.Drawing.Point(1005, 599);
            this.lblValorTotal.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblValorTotal.Name = "lblValorTotal";
            this.lblValorTotal.Size = new System.Drawing.Size(96, 20);
            this.lblValorTotal.TabIndex = 131;
            this.lblValorTotal.Text = "Valor Total";
            // 
            // btnnovo
            // 
            this.btnnovo.AccessibleDescription = "";
            this.btnnovo.AccessibleName = "";
            this.btnnovo.BackColor = System.Drawing.SystemColors.Control;
            this.btnnovo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnnovo.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnnovo.Image = global::F_Aplicacao.Properties.Resources.Novo;
            this.btnnovo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnnovo.Location = new System.Drawing.Point(16, 614);
            this.btnnovo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnnovo.Name = "btnnovo";
            this.btnnovo.Size = new System.Drawing.Size(117, 40);
            this.btnnovo.TabIndex = 132;
            this.btnnovo.Tag = "";
            this.btnnovo.Text = "      &Inserir";
            this.btnnovo.UseVisualStyleBackColor = false;
            this.btnnovo.Click += new System.EventHandler(this.btnnovo_Click);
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
            this.btnExcluir.Location = new System.Drawing.Point(143, 614);
            this.btnExcluir.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(117, 40);
            this.btnExcluir.TabIndex = 133;
            this.btnExcluir.Tag = "";
            this.btnExcluir.Text = "   &Excluir";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            // 
            // txtTotalDesc
            // 
            this.txtTotalDesc.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtTotalDesc.Cursor = System.Windows.Forms.Cursors.No;
            this.txtTotalDesc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalDesc.ForeColor = System.Drawing.Color.Black;
            this.txtTotalDesc.Location = new System.Drawing.Point(728, 624);
            this.txtTotalDesc.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTotalDesc.Multiline = true;
            this.txtTotalDesc.Name = "txtTotalDesc";
            this.txtTotalDesc.ReadOnly = true;
            this.txtTotalDesc.Size = new System.Drawing.Size(183, 31);
            this.txtTotalDesc.TabIndex = 134;
            this.txtTotalDesc.Text = "R$ 0,00";
            this.txtTotalDesc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDescontos
            // 
            this.lblDescontos.AutoSize = true;
            this.lblDescontos.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblDescontos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescontos.ForeColor = System.Drawing.Color.Black;
            this.lblDescontos.Location = new System.Drawing.Point(771, 599);
            this.lblDescontos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDescontos.Name = "lblDescontos";
            this.lblDescontos.Size = new System.Drawing.Size(140, 20);
            this.lblDescontos.TabIndex = 135;
            this.lblDescontos.Text = "Total Descontos";
            // 
            // txtTotalJuros
            // 
            this.txtTotalJuros.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtTotalJuros.Cursor = System.Windows.Forms.Cursors.No;
            this.txtTotalJuros.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalJuros.ForeColor = System.Drawing.Color.Black;
            this.txtTotalJuros.Location = new System.Drawing.Point(537, 624);
            this.txtTotalJuros.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTotalJuros.Multiline = true;
            this.txtTotalJuros.Name = "txtTotalJuros";
            this.txtTotalJuros.ReadOnly = true;
            this.txtTotalJuros.Size = new System.Drawing.Size(183, 31);
            this.txtTotalJuros.TabIndex = 136;
            this.txtTotalJuros.Text = "R$ 0,00";
            this.txtTotalJuros.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblJuros
            // 
            this.lblJuros.AutoSize = true;
            this.lblJuros.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblJuros.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJuros.ForeColor = System.Drawing.Color.Black;
            this.lblJuros.Location = new System.Drawing.Point(622, 599);
            this.lblJuros.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblJuros.Name = "lblJuros";
            this.lblJuros.Size = new System.Drawing.Size(98, 20);
            this.lblJuros.TabIndex = 137;
            this.lblJuros.Text = "Total Juros";
            // 
            // txtValTotDesp
            // 
            this.txtValTotDesp.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.txtValTotDesp.Cursor = System.Windows.Forms.Cursors.No;
            this.txtValTotDesp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValTotDesp.ForeColor = System.Drawing.Color.Black;
            this.txtValTotDesp.Location = new System.Drawing.Point(346, 624);
            this.txtValTotDesp.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtValTotDesp.Multiline = true;
            this.txtValTotDesp.Name = "txtValTotDesp";
            this.txtValTotDesp.ReadOnly = true;
            this.txtValTotDesp.Size = new System.Drawing.Size(183, 31);
            this.txtValTotDesp.TabIndex = 138;
            this.txtValTotDesp.Text = "R$ 0,00";
            this.txtValTotDesp.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTotalDesp
            // 
            this.lblTotalDesp.AutoSize = true;
            this.lblTotalDesp.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.lblTotalDesp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDesp.ForeColor = System.Drawing.Color.Black;
            this.lblTotalDesp.Location = new System.Drawing.Point(395, 599);
            this.lblTotalDesp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalDesp.Name = "lblTotalDesp";
            this.lblTotalDesp.Size = new System.Drawing.Size(134, 20);
            this.lblTotalDesp.TabIndex = 139;
            this.lblTotalDesp.Text = "Total Despesas";
            // 
            // btnExcel
            // 
            this.btnExcel.Image = global::F_Aplicacao.Properties.Resources.Excell;
            this.btnExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExcel.Location = new System.Drawing.Point(968, 233);
            this.btnExcel.Margin = new System.Windows.Forms.Padding(4);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(108, 36);
            this.btnExcel.TabIndex = 23;
            this.btnExcel.Text = "       &Excel";
            this.btnExcel.UseVisualStyleBackColor = true;
            this.btnExcel.Click += new System.EventHandler(this.btnExcel_Click);
            // 
            // frmPainelLancamentoDespesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1113, 667);
            this.Controls.Add(this.txtValTotDesp);
            this.Controls.Add(this.lblTotalDesp);
            this.Controls.Add(this.txtTotalJuros);
            this.Controls.Add(this.lblJuros);
            this.Controls.Add(this.txtTotalDesc);
            this.Controls.Add(this.lblDescontos);
            this.Controls.Add(this.btnnovo);
            this.Controls.Add(this.btnExcluir);
            this.Controls.Add(this.txtContasPagar);
            this.Controls.Add(this.lblValorTotal);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.dataGrid);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmPainelLancamentoDespesa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Painel Lançamento Despesa";
            this.Load += new System.EventHandler(this.frmPainelLancamentoDespesa_Load);
            this.gbxCodigos.ResumeLayout(false);
            this.gbxCodigos.PerformLayout();
            this.gbxDatas.ResumeLayout(false);
            this.gbxDatas.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCodLanc;
        private System.Windows.Forms.TextBox txtCodComp;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCodCat;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCodDesp;
        private System.Windows.Forms.Label lblDespesa;
        private System.Windows.Forms.Label label5;
        internal System.Windows.Forms.ComboBox cmbTipoPagto;
        internal System.Windows.Forms.Label label11;
        internal System.Windows.Forms.ComboBox cmbPagamento;
        internal System.Windows.Forms.Label lblPagto;
        internal System.Windows.Forms.ComboBox cmbRecorrencia;
        internal System.Windows.Forms.Label Label10;
        private System.Windows.Forms.TextBox txtCodPagto;
        internal System.Windows.Forms.Label lblDataPagto;
        internal System.Windows.Forms.TextBox txtDataIniDesp;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.TextBox txtDataFimDesp;
        internal System.Windows.Forms.Label label8;
        internal System.Windows.Forms.TextBox txtDataFimVenc;
        internal System.Windows.Forms.Label label9;
        internal System.Windows.Forms.TextBox txtDataIniVenc;
        internal System.Windows.Forms.Label label12;
        internal System.Windows.Forms.TextBox txtDataFimPagto;
        internal System.Windows.Forms.Label label13;
        internal System.Windows.Forms.TextBox txtDataIniPagto;
        private System.Windows.Forms.GroupBox gbxCodigos;
        private System.Windows.Forms.GroupBox gbxDatas;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDetDesp;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtDescDesp;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtDescCat;
        private System.Windows.Forms.Label label16;
        internal System.Windows.Forms.ComboBox cmbComprador;
        internal System.Windows.Forms.ComboBox cmbFormaPagto;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.DataGridView dataGrid;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.GroupBox groupBox3;
        internal System.Windows.Forms.TextBox txtContasPagar;
        internal System.Windows.Forms.Label lblValorTotal;
        internal System.Windows.Forms.Button btnnovo;
        internal System.Windows.Forms.Button btnExcluir;
        internal System.Windows.Forms.ComboBox cmbMesVenc;
        internal System.Windows.Forms.Label lblVenc;
        internal System.Windows.Forms.ComboBox cmbMesDesp;
        internal System.Windows.Forms.Label lblMesDesp;
        internal System.Windows.Forms.ComboBox cmbAno;
        internal System.Windows.Forms.Label label18;
        internal System.Windows.Forms.TextBox txtTotalDesc;
        internal System.Windows.Forms.Label lblDescontos;
        internal System.Windows.Forms.TextBox txtTotalJuros;
        internal System.Windows.Forms.Label lblJuros;
        internal System.Windows.Forms.TextBox txtValTotDesp;
        internal System.Windows.Forms.Label lblTotalDesp;
        private System.Windows.Forms.CheckBox chkFaturaCartao;
        private System.Windows.Forms.Button btnExcel;
    }
}
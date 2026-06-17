using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmLancamentoRetiradaParcial : Form
    {
        private ConexaoDados conexao;
        int moeda;
        int IdLancInvOrigem;
        decimal aporteIni = 0;
        public double totalContas = 0;
        int ValTipoChamada = 0;
        public frmLancamentoRetiradaParcial(LancamentoInvestimento lancamentoInvestimento, ConexaoDados cx, int tipoChamada)
        {
            InitializeComponent();
            this.conexao = cx;

            ValTipoChamada = tipoChamada;

            if (tipoChamada == 0)
            {
                moeda = lancamentoInvestimento.InvMoeda;
                IdLancInvOrigem = lancamentoInvestimento.IdLancInv;
                aporteIni = lancamentoInvestimento.InvVlrIni;
                CarregaDados(lancamentoInvestimento.IdLancInv);
            }

        }

        private void CarregaDados(int codigo)
        {
            var lancamentoInvestimento_N = new LancamentoInvestimento_N(conexao);
            CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(codigo, "", 1, 2));
            CalcularAporte();
            if (moeda == 0)
            {
                txtCifraoIni.Text = "R$";
                txtCifraoTotal.Text = "R$";
                txtCifraoNew.Text = "R$";
            }
            else
            {
                txtCifraoIni.Text = "US$";
                txtCifraoTotal.Text = "US$";
                txtCifraoNew.Text = "US$";
            }
            txtIdApt.Text = "";
            txtDataApt.Focus();
            string valorAtualConvertido = aporteIni.ToString("N2");
            txtAptIni.Text = valorAtualConvertido;
            txtIdLancInv.Text = IdLancInvOrigem.ToString();
        }

        private void CalcularAporte()
        {
            totalContas = 0;
            _ = new FormataMoeda();
            txtAptTotal.Text = "0,00";

            foreach (DataGridViewRow linha in dataGrid.Rows)
            {
                totalContas += Convert.ToDouble(linha.Cells[50].Value);
                if (totalContas > 0)
                {
                    txtAptTotal.Text = totalContas.ToString();
                    FormataTextMoney.ToMoney(txtAptTotal, "N2");
                }
            }
        }

        private void CarregaDataGridMovto(LancamentoInvestimento_C lancamentoInvestimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.AutoGenerateColumns = true;
            dataGrid.DataSource = lancamentoInvestimento_C;
            dataGrid.AutoGenerateColumns = false;

            if (dataGrid.RowCount > 0)
            {
                if (Convert.ToInt32(dataGrid.Rows[0].Cells[48].Value.ToString()) == 0)
                {
                    dataGrid.DataSource = null;
                }
            }
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdLancInv", "IdAporte", "DataAporte", "ValorAporte", "CodUserLancApt", "UserLancApt", "DtLancApt", "CodUserAltApt", "UserAltApt", "DtAltApt", "LancAporteIni" });
            //formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Vlr. Atual", "Vlr. Liquído", "Dt. Atualização", "Rend. Bruto", "Rend. Líquido",  "Movto.", "Cod. User Lanc.", "User. Lanc.", "Dt. Lanc.", "Cod. User Alt.", "User. Alteração", "Dt. Alt." });
            dataGrid.Columns["IdAporte"].DisplayIndex = 0; //ok
            dataGrid.Columns["IdAporte"].HeaderText = "Id Aporte";
            dataGrid.Columns["DataAporte"].DisplayIndex = 1; //ok
            dataGrid.Columns["DataAporte"].HeaderText = "Data Aporte";
            dataGrid.Columns["ValorAporte"].DisplayIndex = 2; //ok
            dataGrid.Columns["ValorAporte"].HeaderText = "Valor Aporte";
            dataGrid.Columns["IdLancInv"].DisplayIndex = 3; // ok
            dataGrid.Columns["IdLancInv"].HeaderText = "Id Invest.";
            dataGrid.Columns["LancAporteIni"].DisplayIndex = 4; // ok
            dataGrid.Columns["LancAporteIni"].HeaderText = "Lanc. Aporte Ini.";
            dataGrid.Columns["DtLancApt"].DisplayIndex = 5;
            dataGrid.Columns["DtLancApt"].HeaderText = "Data Lançamento";
            dataGrid.Columns["CodUserLancApt"].DisplayIndex = 6;
            dataGrid.Columns["CodUserLancApt"].HeaderText = "Cod. User Lanc.";
            dataGrid.Columns["UserLancApt"].DisplayIndex = 7;
            dataGrid.Columns["UserLancApt"].HeaderText = "User Lançamento";
            dataGrid.Columns["DtAltApt"].DisplayIndex = 8;
            dataGrid.Columns["DtAltApt"].HeaderText = "Data Alteração.";
            dataGrid.Columns["CodUserAltApt"].DisplayIndex = 9;
            dataGrid.Columns["CodUserAltApt"].HeaderText = "Cod. User Alt.";
            dataGrid.Columns["UserAltApt"].DisplayIndex = 10;
            dataGrid.Columns["UserAltApt"].HeaderText = "User. Alteração";

            formataGridView.DefinirLarguraColunas(new List<int>() { 100, 100, 130, 120, 160, 160, 160, 130, 140, 140, 160 });
        }

        private void LimparCampos()
        {
            txtAptNovo.Clear();
            txtIdApt.Text = "";
            txtDataApt.Text = DateTime.Now.ToShortDateString();
        }

        public int SequenceIdApt(LancamentoInvestimento lancamentoInvestimento)
        {
            return lancamentoInvestimento.IdSeqApt = new LancamentoInvestimento_N(conexao).NewIdAporte();
        }

        private void Acaoes(LancamentoInvestimento lancamentoInvestimento, int tipo)
        {
            /*Tipo
             0 - Inclusão e Alteração
             1 - 
            */
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);

            if (ValTipoChamada == 0)
            {
                cx.Conectar();
                cx.IniciarTransacao();

            }

            LancamentoInvestimento_N lancamentoInvestimento_N_cx = new LancamentoInvestimento_N(cx);
            LancamentoInvestimento_N lancamentoInvestimento_N = new LancamentoInvestimento_N(conexao);

            try
            {
                if (tipo == 0)
                {
                    if (txtIdApt.Text == "")
                    {
                        SequenceIdApt(lancamentoInvestimento);
                        lancamentoInvestimento.IdAporte = lancamentoInvestimento.IdSeqApt;
                        lancamentoInvestimento.CodUserLancApt = Convert.ToInt32(txtuserlancApt.Text);
                        lancamentoInvestimento.DtLancApt = DateTime.Now;
                        lancamentoInvestimento.CodUserAltApt = Convert.ToInt32(txtuseraltApt.Text);
                        lancamentoInvestimento.DtAltApt = lancamentoInvestimento.DtLancApt;
                        lancamentoInvestimento.LancAporteIni = false;
                    }
                    else if (Convert.ToInt32(txtIdApt.Text) > 0)
                    {
                        lancamentoInvestimento.IdAporte = Convert.ToInt32(txtIdApt.Text);
                        lancamentoInvestimento.DtAltApt = DateTime.Now;
                    }

                    lancamentoInvestimento.IdLancInv = IdLancInvOrigem;
                    lancamentoInvestimento.DataAporte = Convert.ToDateTime(txtDataApt.Text);
                    lancamentoInvestimento.ValorAporte = Convert.ToDecimal(txtAptNovo.Text);
                    lancamentoInvestimento.CodUserAltApt = Convert.ToInt32(txtuseraltApt.Text);

                    if (lancamentoInvestimento.IdSeqApt > 0)
                    {
                        lancamentoInvestimento_N_cx.InserirAporte(lancamentoInvestimento);

                        //Inclusão na tabela de Movimento
                        frmMovInvestimento fMovto = new frmMovInvestimento(lancamentoInvestimento, cx, 1);
                        lancamentoInvestimento.InvIdMovto = fMovto.SequenceIdMovto(lancamentoInvestimento);
                        lancamentoInvestimento.LancMovtoIni = false;
                        lancamentoInvestimento.CodUserLancMov = lancamentoInvestimento.CodUserLancApt;
                        lancamentoInvestimento.DataLancMov = DateTime.Now;
                        lancamentoInvestimento.CodUserAltMov = lancamentoInvestimento.CodUserAltApt;
                        lancamentoInvestimento.DataAltMov = lancamentoInvestimento.DataLancMov;
                        lancamentoInvestimento.IdLancInv = lancamentoInvestimento.IdLancInv;
                        lancamentoInvestimento.InvDtRendAtu = lancamentoInvestimento.DataAporte;

                        // Cálculo do valor do movimento atual +  valor do último movimento
                        List<LancamentoInvestimento> listaMovto = new List<LancamentoInvestimento>();
                        listaMovto = lancamentoInvestimento_N.UltimoMvto(lancamentoInvestimento.IdLancInv);
                        int validarMovto = 0;
                        decimal valorAtu = 0;
                        decimal valorLiq = 0;
                        decimal rendBru = 0;
                        decimal rendLiq = 0;

                        if (listaMovto != null)
                        {
                            validarMovto = listaMovto.Count;

                            if (validarMovto == 1)
                            {
                                foreach (LancamentoInvestimento valores in listaMovto)
                                {
                                    valorAtu = valores.InvVlrAtu;
                                    valorLiq = valores.InvVlrLiq;
                                    rendBru = valores.InvRendBruAtu;
                                    rendLiq = valores.InvRendLiqAtu;
                                }

                                lancamentoInvestimento.InvVlrAtu = lancamentoInvestimento.ValorAporte + valorAtu;
                                lancamentoInvestimento.InvVlrLiq = lancamentoInvestimento.ValorAporte + valorLiq;
                                lancamentoInvestimento.InvRendBruAtu = rendBru;
                                lancamentoInvestimento.InvRendLiqAtu = rendLiq;
                                //lancamentoInvestimento.AporteTotal = Convert.ToDecimal(txtAptTotal.Text) + Convert.ToDecimal(txtAptNovo.Text);
                                //txtAptTotal.Text = lancamentoInvestimento.AporteTotal.ToString();

                                //if (lancamentoInvestimento.InvVlrAtu > 0)
                                //{
                                //    double valorConvB = Math.Round(Convert.ToDouble(lancamentoInvestimento.InvVlrAtu) - Convert.ToDouble(lancamentoInvestimento.AporteTotal), 2);
                                //    decimal valorRendBruConv = Convert.ToDecimal(valorConvB);
                                //    lancamentoInvestimento.InvRendBruAtu = valorRendBruConv;
                                //}
                                //else
                                //{
                                //    lancamentoInvestimento.InvRendBruAtu = 0;
                                //}

                                //if (lancamentoInvestimento.InvVlrLiq > 0)
                                //{
                                //    double valorConvL = Math.Round(Convert.ToDouble(lancamentoInvestimento.InvVlrLiq) - Convert.ToDouble(lancamentoInvestimento.AporteTotal), 2);
                                //    decimal valorRendLiqConv = Convert.ToDecimal(valorConvL);
                                //    lancamentoInvestimento.InvRendLiqAtu = valorRendLiqConv;
                                //}
                                //else
                                //{
                                //    lancamentoInvestimento.InvRendLiqAtu = 0;
                                //}
                            }
                        }
                        else
                        {

                            lancamentoInvestimento.InvVlrAtu = lancamentoInvestimento.ValorAporte;
                            lancamentoInvestimento.InvVlrLiq = lancamentoInvestimento.ValorAporte;
                            lancamentoInvestimento.InvRendBruAtu = 0;
                            lancamentoInvestimento.InvRendLiqAtu = 0;
                        }

                        if (lancamentoInvestimento.InvIdMovto > 0)
                        {
                            lancamentoInvestimento_N_cx.InserirMovto(lancamentoInvestimento, 1);
                        }
                        else
                        {
                            MFMessageBox.Show("Não foi possível inserir o Lançamento de Movimento do Investimento. ", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.DialogResult = DialogResult.No;
                            cx.CancelarTransacao();
                            cx.Desconectar();
                            return;
                        }

                        MFMessageBox.Show("Registro inserido com sucesso. Código:" + lancamentoInvestimento.IdSeqApt, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                        if (ValTipoChamada == 0)
                        {
                            cx.TerminarTransacao();
                            cx.Desconectar();
                        }
                        CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(lancamentoInvestimento.IdLancInv, "", 1, 2));
                        CalcularAporte();
                    }
                    else
                    {
                        if (lblAporteIni.Text == "True")
                        {
                            MFMessageBox.Show("Movimento inicial de aporte não pode ser alterado nessa tela, utilize a tela de lançamento investimento.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                        lancamentoInvestimento_N_cx.AlterarAporte(lancamentoInvestimento);

                        MFMessageBox.Show("Registro alterado com sucesso. Código:" + lancamentoInvestimento.IdAporte, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimparCampos();
                        if (ValTipoChamada == 0)
                        {
                            cx.TerminarTransacao();
                            cx.Desconectar();
                        }
                        CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(lancamentoInvestimento.IdLancInv, "", 1, 2));
                        CalcularAporte();
                    }
                }
                else if (tipo == 1)
                {
                    lancamentoInvestimento.IdLancInv = IdLancInvOrigem;
                    if (String.IsNullOrEmpty(txtIdApt.Text))
                    {
                        lancamentoInvestimento.IdAporte = 0;
                    }
                    else
                    {
                        lancamentoInvestimento.IdAporte = Convert.ToInt32(txtIdApt.Text);
                    }
                    if (lancamentoInvestimento.IdAporte == 0)
                    {
                        MFMessageBox.Show("Nenhum registro selecionado para exclusão.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    if (lblAporteIni.Text == "True")
                    {
                        MFMessageBox.Show("Movimento inicial de aporte não pode ser excluído.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    lancamentoInvestimento_N_cx.ExcluirAporte(lancamentoInvestimento.IdAporte);

                    MFMessageBox.Show("Registro excluído com sucesso. Código: " + lancamentoInvestimento.IdAporte, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimparCampos();
                    CalcularAporte();
                    lblAporteIni.Text = "Carregar Info";
                    if (ValTipoChamada == 0)
                    {
                        cx.TerminarTransacao();
                        cx.Desconectar();
                    }

                    CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(lancamentoInvestimento.IdLancInv, "", 1, 2));
                }

            }
            catch (Exception ex)
            {
                MFMessageBox.Show("Não foi possível concluir o processo. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.No;
                if (ValTipoChamada == 0)
                {
                    cx.CancelarTransacao();
                }

            }
        }

        private void RegistroSelecionado()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            LancamentoInvestimento lancamentoInvestimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as LancamentoInvestimento);
            string valorAptConvertido = lancamentoInvestimentoSelecionado.ValorAporte.ToString("N2");

            txtIdApt.Text = lancamentoInvestimentoSelecionado.IdAporte.ToString();
            txtDataApt.Text = lancamentoInvestimentoSelecionado.DataAporte.ToString();
            txtAptNovo.Text = valorAptConvertido;
            txtdataaltApt.Text = DateTime.Now.ToString();
            lblAporteIni.Text = lancamentoInvestimentoSelecionado.LancAporteIni.ToString();

        }

        private bool ValidaCampos()
        {
            // String que representará todos os campos em branco.
            string campos = "";
            string invMovto = "";
            var nomeCampoText = "";
            foreach (Control controle in this.Controls)
            {
                if (controle is TextBox)
                {
                    nomeCampoText = controle.Name;
                    if (nomeCampoText == "txtIdApt")
                    {
                        invMovto = controle.Text;
                    }
                }
                // Coloquei para também aceitar RichTextBox, por isso se lembre dos parênteses, sem eles só será analisado os RichTextBox.

                //if (Convert.ToDouble(txtVlrRendBru.Text) > 0 && Convert.ToDouble(txtVlrRendBru.Text) > 0 )
                //{

                //}
                if (controle is TextBox || controle is RichTextBox || controle is ComboBox)
                {
                    if (controle is TextBox)
                    {
                        int naoValidaCampo = 0;
                        if (nomeCampoText == "txtDataApt" || nomeCampoText == "txtAptNovo")
                        {
                            naoValidaCampo = 1;
                        }

                        if (naoValidaCampo == 0)
                        {
                            if (controle.Visible == true && controle.Text == "0,00" || string.IsNullOrEmpty(controle.Text) || string.IsNullOrWhiteSpace(controle.Text))
                            {
                                var nomeCampo = controle.Name;
                                campos += controle.Tag + ", " + "\n";

                            }
                        }
                    }
                }
            }
            // Modificadores da mensagem que será mostrada para o usuário.



            if (txtAptNovo.Text == "" || txtAptNovo.Text == "0,00")
            {
                invMovto = "00";
            }

            if (invMovto == "00")
            {
                MFMessageBox.Show(string.Format("Nenhum movimento selecionado"), "Validação Campos não Preenchidos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtIdApt.Text = "";
                return false;
            }

            if (!string.IsNullOrEmpty(campos))
            {

                campos = campos.Substring(0, campos.Length - 3);
                int x = campos.LastIndexOf(',');
                if (x > 0)
                {
                    campos = campos.Remove(x, 2);
                    campos = campos.Insert(x, " e");
                }


                // E finalmente a MessageBox é exibida para o usuário.
                MFMessageBox.Show(string.Format("Por favor preencha o(s) campo(s): " + "\n" + campos), "Validação Campos não Preenchidos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                // Recomendo que use string.Format ao invés de usar +, pois assim seu programa rodará mais fluidamente.
                return false;
            }
            return true;
        }

        private void Gravar()
        {
            if (ValidaCampos() == false)
            {
                return;
            }
            LancamentoInvestimento lancamentoInvestimento = new LancamentoInvestimento();
            int tipoGravar = 0;
            Acaoes(lancamentoInvestimento, tipoGravar);

        }

        private void Excluir()
        {
            LancamentoInvestimento lancamentoInvestimento = new LancamentoInvestimento();
            int tipoExcluir = 1;
            Acaoes(lancamentoInvestimento, tipoExcluir);
        }

        private void txtAptNovo_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtAptNovo);
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
            CalcularAporte();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dataGrid_DoubleClick(object sender, EventArgs e)
        {
            RegistroSelecionado();
        }
    }
}

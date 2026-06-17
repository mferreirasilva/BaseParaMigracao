using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Exec
{
    public partial class frmMovInvestimento : Form
    {
        private ConexaoDados conexao;
        int moeda;
        int IdLancInvOrigem;
        decimal valorIni = 0;
        int ValTipoChamada = 0;
        public frmMovInvestimento(LancamentoInvestimento lancamentoInvestimento, ConexaoDados cx, int tipoChamada)
        {
            InitializeComponent();
            this.conexao = cx;
            ValTipoChamada = tipoChamada;

            if (tipoChamada == 0)
            {
                moeda = lancamentoInvestimento.InvMoeda;
                IdLancInvOrigem = lancamentoInvestimento.IdLancInv;
                valorIni = lancamentoInvestimento.AporteTotal;
                CarregaDados(lancamentoInvestimento.IdLancInv);
            }

        }

        private void CarregaDados(int codigo)
        {
            var lancamentoInvestimento_N = new LancamentoInvestimento_N(conexao);
            CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(codigo, "", 1, 1));
            if (moeda == 0)
            {
                txtCifraoAtu.Text = "R$";
                txtCifraoVlrLiq.Text = "R$";
                txtCifraoBru.Text = "R$";
                txtCifraoLiq.Text = "R$";
                txtValorIni.Text = "R$";
            }
            else
            {
                txtCifraoAtu.Text = "US$";
                txtCifraoVlrLiq.Text = "US$";
                txtCifraoBru.Text = "US$";
                txtCifraoLiq.Text = "US$";
                txtCifraoIni.Text = "US$";
            }
            txtDtRendAtu.Focus();
            string valorAtualConvertido = valorIni.ToString("N2");
            txtValorIni.Text = valorAtualConvertido;
        }

        public int SequenceIdMovto(LancamentoInvestimento lancamentoInvestimento)
        {
            return lancamentoInvestimento.IdSeqMov = new LancamentoInvestimento_N(conexao).NewIdMovto();
        }

        private void CarregaDataGridMovto(LancamentoInvestimento_C lancamentoInvestimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.AutoGenerateColumns = true;
            dataGrid.DataSource = lancamentoInvestimento_C;
            dataGrid.AutoGenerateColumns = false;

            if (dataGrid.RowCount > 0)
            {
                if (Convert.ToInt32(dataGrid.Rows[0].Cells[32].Value.ToString()) == 0)
                {
                    dataGrid.DataSource = null;
                }
            }
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdLancInv", "InvVlrAtu", "InvVlrLiq", "DataLancMov", "InvRendBruAtu", "InvRendLiqAtu", "InvDtRendAtu", "InvIdMovto", "CodUserLancMov", "UserLancMov", "CodUserAltMov", "UserAltMov", "DataAltMov", "LancMovtoIni" });
            //formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Vlr. Atual", "Vlr. Liquído", "Dt. Atualização", "Rend. Bruto", "Rend. Líquido",  "Movto.", "Cod. User Lanc.", "User. Lanc.", "Dt. Lanc.", "Cod. User Alt.", "User. Alteração", "Dt. Alt." });
            dataGrid.Columns["InvDtRendAtu"].DisplayIndex = 0; //ok
            dataGrid.Columns["InvDtRendAtu"].HeaderText = "Dt. Atualização";
            dataGrid.Columns["InvVlrAtu"].DisplayIndex = 1; //ok
            dataGrid.Columns["InvVlrAtu"].HeaderText = "Vlr. Atual";
            dataGrid.Columns["InvVlrLiq"].DisplayIndex = 2; //ok
            dataGrid.Columns["InvVlrLiq"].HeaderText = "Vlr. Liquído";
            dataGrid.Columns["InvRendBruAtu"].DisplayIndex = 3; // ok
            dataGrid.Columns["InvRendBruAtu"].HeaderText = "Rend. Bruto";
            dataGrid.Columns["InvRendLiqAtu"].DisplayIndex = 4; // ok
            dataGrid.Columns["InvRendLiqAtu"].HeaderText = "Rend. Líquido";
            dataGrid.Columns["IdLancInv"].DisplayIndex = 5; // ok
            dataGrid.Columns["IdLancInv"].HeaderText = "Código";
            dataGrid.Columns["InvIdMovto"].DisplayIndex = 6; // ok     
            dataGrid.Columns["InvIdMovto"].HeaderText = "Movto.";
            dataGrid.Columns["LancMovtoIni"].DisplayIndex = 7; //32
            dataGrid.Columns["LancMovtoIni"].HeaderText = "Lanc. Ini.";
            dataGrid.Columns["DataLancMov"].DisplayIndex = 8; //32
            dataGrid.Columns["DataLancMov"].HeaderText = "Dt. Lanc.";
            dataGrid.Columns["CodUserLancMov"].DisplayIndex = 9;
            dataGrid.Columns["CodUserLancMov"].HeaderText = "Cod. User Lanc.";
            dataGrid.Columns["UserLancMov"].DisplayIndex = 10;
            dataGrid.Columns["UserLancMov"].HeaderText = "User. Lanc.";
            dataGrid.Columns["DataAltMov"].DisplayIndex = 11;
            dataGrid.Columns["DataAltMov"].HeaderText = "Dt. Alt.";
            dataGrid.Columns["CodUserAltMov"].DisplayIndex = 12;
            dataGrid.Columns["CodUserAltMov"].HeaderText = "Cod. User Alt.";
            dataGrid.Columns["UserAltMov"].DisplayIndex = 13;
            dataGrid.Columns["UserAltMov"].HeaderText = "User. Alteração";

            formataGridView.DefinirLarguraColunas(new List<int>() { 60, 120, 120, 120, 130, 120, 160, 160, 120, 130, 140, 140, 110,110 });
        }

        private void LimparCampos()
        {
            txtValorBruto.Clear();
            txtValorLiquido.Clear();
            txtVlrRendBru.Clear();
            txtVlrRendLiq.Clear();
            txtIdMov.Text = "00";
            txtDtRendAtu.Text = DateTime.Now.ToShortDateString();
        }

        private void Acaoes(LancamentoInvestimento lancamentoInvestimento, int tipo)
        {
            /*Tipo
             0 - 
             1 - 
            */
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);

            LancamentoInvestimento_N lancamentoInvestimento_N = new LancamentoInvestimento_N(conexao);
            try
            {
                if (tipo == 0)
                {

                    if (txtIdMov.Text == "0")
                    {
                        SequenceIdMovto(lancamentoInvestimento);
                        lancamentoInvestimento.InvIdMovto = lancamentoInvestimento.IdSeqMov;
                        lancamentoInvestimento.LancMovtoIni = false;
                        lancamentoInvestimento.CodUserLancMov = Convert.ToInt32(txtuserlanc.Text);
                        lancamentoInvestimento.DataLancMov = DateTime.Now;
                        lancamentoInvestimento.DataAltMov = lancamentoInvestimento.DataLancMov;
                    }
                    else if (Convert.ToInt32(txtIdMov.Text) > 0)
                    {
                        lancamentoInvestimento.InvIdMovto = Convert.ToInt32(txtIdMov.Text);
                        lancamentoInvestimento.DataAltMov = DateTime.Now;
                    }

                    lancamentoInvestimento.IdLancInv = IdLancInvOrigem;
                    lancamentoInvestimento.InvDtRendAtu = Convert.ToDateTime(txtDtRendAtu.Text);
                    lancamentoInvestimento.InvVlrAtu = Convert.ToDecimal(txtValorBruto.Text);
                    lancamentoInvestimento.InvVlrLiq = Convert.ToDecimal(txtValorLiquido.Text);
                    lancamentoInvestimento.InvRendBruAtu = Convert.ToDecimal(txtVlrRendBru.Text);
                    lancamentoInvestimento.InvRendLiqAtu = Convert.ToDecimal(txtVlrRendLiq.Text);
                    lancamentoInvestimento.CodUserAltMov = Convert.ToInt32(txtuseralt.Text);

                    if (lancamentoInvestimento.IdSeqMov > 0)
                    {
                        lancamentoInvestimento_N.InserirMovto(lancamentoInvestimento, 0);
                        MFMessageBox.Show("Registro inserido com sucesso. Código:" + lancamentoInvestimento.IdSeqMov, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(lancamentoInvestimento.IdLancInv, "", 1, 1));
                        LimparCampos();

                    }
                    else
                    {
                        lancamentoInvestimento_N.AlterarMovto(lancamentoInvestimento, 0);
                        MFMessageBox.Show("Registro alterado com sucesso. Código:" + lancamentoInvestimento.InvIdMovto, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(lancamentoInvestimento.IdLancInv, "", 1, 1));
                        LimparCampos();
                    }
                }
                else if (tipo == 1)
                {
                    lancamentoInvestimento.IdLancInv = IdLancInvOrigem;
                    lancamentoInvestimento.InvIdMovto = Convert.ToInt32(txtIdMov.Text);
                    if (lancamentoInvestimento.InvIdMovto == 0)
                    {
                        MFMessageBox.Show("Nenhum registro selecionado para exclusão.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    if (ValTipoChamada == 0)
                    {
                        lancamentoInvestimento_N.ExcluirMovto(lancamentoInvestimento.InvIdMovto,0);
                    }
                    else
                    {
                        lancamentoInvestimento_N.ExcluirMovto(lancamentoInvestimento.InvIdMovto, 1);
                    }

                    MFMessageBox.Show("Registro excluído com sucesso. Código: " + lancamentoInvestimento.InvIdMovto, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CarregaDataGridMovto(lancamentoInvestimento_N.CarregaDados(lancamentoInvestimento.IdLancInv, "", 1, 1));
                    LimparCampos();
                }

            }
            catch (Exception ex)
            {
                MFMessageBox.Show("Não foi possível concluir o Lançamento de Movimento Investimento. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.No;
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
            string valorAtuDespConvertido = lancamentoInvestimentoSelecionado.InvVlrAtu.ToString("N2");
            string valorAtuLiqDespConvertido = lancamentoInvestimentoSelecionado.InvVlrLiq.ToString("N2");
            string valorBruConvertido = lancamentoInvestimentoSelecionado.InvRendBruAtu.ToString("N2");
            string valorLiqDespConvertido = lancamentoInvestimentoSelecionado.InvRendLiqAtu.ToString("N2");

            txtIdMov.Text = lancamentoInvestimentoSelecionado.InvIdMovto.ToString();
            txtDtRendAtu.Text = lancamentoInvestimentoSelecionado.InvDtRendAtu.ToString();
            txtValorBruto.Text = valorAtuDespConvertido;
            txtValorLiquido.Text = valorAtuLiqDespConvertido;
            txtVlrRendBru.Text = valorBruConvertido;
            txtVlrRendLiq.Text = valorLiqDespConvertido;
            txtdataalt.Text = DateTime.Now.ToString();
            if (lancamentoInvestimentoSelecionado.LancMovtoIni == true)
            {
                lblMovtoIni.Text = "Sim";
            }
            else
            {
                lblMovtoIni.Text = "Não";
            }
   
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
                    if (nomeCampoText == "txtIdMov")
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
                        if (nomeCampoText == "txtVlrRendBru" || nomeCampoText == "txtVlrRendLiq")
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

            if (invMovto == "00" || string.IsNullOrEmpty(invMovto))
            {
                MFMessageBox.Show(string.Format("Nenhum movimento selecionado"), "Validação Campos não Preenchidos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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

            if (lblMovtoIni.Text == "Sim")
            {
                MFMessageBox.Show(string.Format("Registro inicial de movimento investimento, não pode ser alterado nessa tela." +
                    " Alteração permitida somente pela tela de lançamento de investimento. "), 
                    " Validação Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
            if (lblMovtoIni.Text == "Sim")
            {
                MFMessageBox.Show(string.Format("Registro inicial de movimento investimento, não pode ser excluído nessa tela." +
                    " Exclusão permitida somente pela tela de lançamento de investimento. "),
                    " Validação Campos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Acaoes(lancamentoInvestimento, tipoExcluir);
        }

        private void btnIncluirAtu_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        private void btnRemoverAtu_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }



        private void dataGrid_DoubleClick(object sender, EventArgs e)
        {
            RegistroSelecionado();
        }

        private void txtValorBruto_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValorBruto);
        }

        private void txtValorLiquido_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtValorLiquido);
        }

        private void txtVlrRendBru_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtVlrRendBru);
        }

        private void txtVlrRendLiq_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtVlrRendLiq);
        }

        private void txtValorBruto_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtValorBruto.Text) && txtValorBruto.Text != "0,00")
            {
                double valorConvB = Math.Round(Convert.ToDouble(txtValorBruto.Text) - Convert.ToDouble(txtValorIni.Text), 2);
                string valorRendConv = valorConvB.ToString("N2");
                txtVlrRendBru.Text = valorRendConv;
            }
        }

        private void txtValorLiquido_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtValorLiquido.Text) && txtValorLiquido.Text != "0,00")
            {
                double valorConvL = Math.Round(Convert.ToDouble(txtValorLiquido.Text) - Convert.ToDouble(txtValorIni.Text), 2);
                string valorRendLiq = valorConvL.ToString("N2");

                txtVlrRendLiq.Text = valorRendLiq;
            }
        }
    }
}

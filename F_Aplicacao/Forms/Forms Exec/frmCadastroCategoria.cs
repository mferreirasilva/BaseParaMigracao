using System;
using System.Drawing;
using System.Windows.Forms;
using C_Objeto_Transferencia;
using C_Negocios;
using C_Acesso_a_Dados;
using System.Collections.Generic;
using System.Globalization;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmCategoriaCadastrar : Form
    {
        AcaoNaTela acaoNaTelaSelecionada;
        DateTime dataHora;
#pragma warning disable CS0414 // O campo "frmCategoriaCadastrar.tipoRegistro" é atribuído, mas seu valor nunca é usado
        int tipoRegistro = 0;
#pragma warning restore CS0414 // O campo "frmCategoriaCadastrar.tipoRegistro" é atribuído, mas seu valor nunca é usado
        double ValorOriginal = 0;
        public Categoria_Meta metaSelecionada { get; set; }
        public Categoria_Meta recarregarCategoria { get; set; }

        public int IdMetaSelecionada { get; set; }
        public int CodEmprSelecionada { get; set; }

        private ConexaoDados conexao;

        public frmCategoriaCadastrar(AcaoNaTela acaoNaTela, Categoria categoria, Categoria_Meta categoriaMeta, ConexaoDados cx)
        {
            InitializeComponent();

            this.acaoNaTelaSelecionada = acaoNaTela;
            this.conexao = cx;
            recarregarCategoria = categoriaMeta;

            txtDataMetaCat.MaxLength = 10;

            //categoriaMeta.CodEmpr = frmLogin.CodEmprLogada;
            if (acaoNaTela == AcaoNaTela.Inserir)
            {
                this.Text = "Inserir Categoria";
                ActiveControl = txtDescricao;
                chkAtivo.Checked = true;
                if (frmLogin.CodPerfilLogado == 0)
                {
                    cmbEmprPad.Enabled = false;
                    cmbEmprPad.BackColor = Color.White;
                }
                else
                {
                    CarregaEmpresa();

                }

            }
            else if (acaoNaTela == AcaoNaTela.Alterar)
            {
                this.Text = "Alterar Categoria";
                CarregarTela(categoriaMeta);

                txtMetaCat.Enabled = true;
                txtDataMetaCat.Enabled = true;
                txtQtdeRecor.Enabled = true;
                btnIncluirMeta.Enabled = true;
                btnRemover.Enabled = true;
                ActiveControl = txtDescricao;

            }
            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                this.Text = "Consultar Categoria";
                CarregarTela(categoriaMeta);
                txtDescricao.ReadOnly = true;
                txtMetaCat.ReadOnly = true;
                txtDataMetaCat.ReadOnly = true;
                chkAtivo.Enabled = false;
                cmbEmprPad.Enabled = false;
                txtDescricao.TabStop = false;
                txtDescricao.BackColor = Color.White;
                cmbEmprPad.BackColor = Color.White;
                btnGravar.Visible = false;
                btnCancelar.Text = "       Fechar";
                btnCancelar.Focus();
            }
        }

        private void CarregarTela(Categoria_Meta categoriaMeta)
        {
            CarregaEmpresa();
            txtCodigo.Text = categoriaMeta.CodCat.ToString();
            categoriaMeta.CodEmpr = Convert.ToInt32(frmLogin.CodEmprLogada);
            categoriaMeta.AbrevEmpr = frmLogin.AbrevEmprLogada;
            txtCodigo.Text = categoriaMeta.IdCat.ToString();
            txtDescricao.Text = categoriaMeta.Descricao;
            if (categoriaMeta.Ativo == true)
                chkAtivo.Checked = true;
            else
                chkAtivo.Checked = false;

            if (categoriaMeta.FaturaCartao == true)
                chkFatura.Checked = true;
            else
                chkFatura.Checked = false;

            if (categoriaMeta.CarregarTodos == true)
                chkTodos.Checked = true;
            else
                chkTodos.Checked = false;

            if (categoriaMeta.CodEmpr > 0)
            {
                cmbEmprPad.Text = categoriaMeta.AbrevEmpr;
                cmbEmprPad.SelectedValue = categoriaMeta.CodEmpr.ToString();
            }
            else
            {
                cmbEmprPad.SelectedIndex = -1;
            }
            if (frmLogin.CodPerfilLogado == 0)
            {
                cmbEmprPad.Enabled = false;
                cmbEmprPad.BackColor = Color.White;
            }
            txtuserlanc.Text = categoriaMeta.UserLanc.ToString();
            txtdatalanc.Text = categoriaMeta.DtLanc.ToString();
            txtuseralt.Text = categoriaMeta.UserAlt.ToString();
            txtdataalt.Text = categoriaMeta.DtAlt.ToString();
            BuscarMeta(categoriaMeta);
            metaSelecionada = categoriaMeta;
        }

        private void CarregaEmpresa()
        {
            var usuario_N = new Usuario_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbEmprPad.DataSource = usuario_N.CarregaEmpresa();
            cmbEmprPad.DisplayMember = "Abrev_Empr";
            cmbEmprPad.ValueMember = "Cod_Empr";
        }

        private void CarregaDataGridMeta(Categoria_Meta_C categoriaMeta_C)
        {
            dataGridMeta.DataSource = null;
            dataGridMeta.DataSource = categoriaMeta_C;
            FormataGridView formataGridView = new FormataGridView(dataGridMeta);
            formataGridView.DefinirVisibilidade(new List<string>() { "ValorMeta", "DataMeta", "CodEmpr", "AbrevEmpr" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Valor Meta", "Data Meta", "Cod. Empr.", "Empresa" });
            this.dataGridMeta.Columns[2].DefaultCellStyle.Format = "c2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 125, 120, 110, 123 });
        }

        private void Consultar()
        {
            if (dataGridMeta.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Categoria_Meta metaSelecionada = (dataGridMeta.SelectedRows[0].DataBoundItem as Categoria_Meta);
            txtMetaCat.Text = metaSelecionada.ValorMeta.ToString();
            txtDataMetaCat.Text = metaSelecionada.DataMeta.ToString();
        }

        private void SelecaoRegistro()
        {
            if (dataGridMeta.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            ValorOriginal = 0;
            txtDataMetaCat.Clear();
            txtQtdeRecor.Clear();
            metaSelecionada = (dataGridMeta.SelectedRows[0].DataBoundItem as Categoria_Meta);
            txtMetaCat.Text = string.Format(CultureInfo.GetCultureInfo("pt-BR"), "{0:N}", metaSelecionada.ValorMeta);
            txtDataMetaCat.Text = metaSelecionada.DataMeta.ToShortDateString();
            IdMetaSelecionada = metaSelecionada.IdMeta;
            ValorOriginal = metaSelecionada.ValorMeta;
            txtIdVinculo.Text = metaSelecionada.IdRecor.ToString();

            if (metaSelecionada.IdMeta > 0)
            {
                txtDataMetaCat.Enabled = false;
                txtQtdeRecor.Enabled = false;
                //var categoria_N = new Categoria_N(conexao);
                //string retorno = categoria_N.UltimaMetaCat(metaSelecionada.IdCat);
                //if (!string.IsNullOrEmpty(retorno))
                //{
                //    try
                //    {
                //        DateTime ultimaMetaCat = Convert.ToDateTime(retorno);
                //        if (metaSelecionada.DataMeta < ultimaMetaCat)
                //        {
                //            //MFMessageBox.Show("Meta selecionada não é á ultima cadastrada para a categoria, selecione a última meta para gerar recorrência!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //            //return;
                //            txtQtdeRecor.Enabled = false;
                //        }
                //        else
                //        {
                //            txtQtdeRecor.Enabled = true;
                //        }
                //    }
                //    catch (Exception)
                //    {

                //        return;
                //    }
                //}

                if (metaSelecionada.IdRecor > 0)
                {
                    lblNumRecor.Text = metaSelecionada.NumRecor.ToString();
                    //txtQtdeRecor.Enabled = false;
                }
                else
                {
                    lblNumRecor.Text = 0.ToString();
                }
            }
        }

        private void BuscarMeta(Categoria_Meta categoria_Meta)
        {
            var categoria_N = new Categoria_N(conexao);
            CarregaDataGridMeta(categoria_N.CarregaDadosMeta(categoria_Meta));
        }

        public int SequenceIdCat(Categoria_Meta categoriaMeta)
        {
            categoriaMeta.SeqIdCat = Convert.ToInt32(new Categoria_N(conexao).NewID());
            return categoriaMeta.SeqIdCat;
        }

        public int SequenceIdMeta(Categoria_Meta categoriaMeta)
        {
            categoriaMeta.SeqIdMeta = Convert.ToInt32(new Categoria_N(conexao).NewIdMeta());
            return categoriaMeta.SeqIdMeta;
        }

        public int SequenceIdRecor(Categoria_Meta categoriaMeta)
        {
            categoriaMeta.IdRecor = Convert.ToInt32(new Categoria_N(conexao).NewIdRecor());
            return categoriaMeta.IdRecor;
        }

        private void txtData(object sender, KeyPressEventArgs e, TextBox txt)
        {
            if (txt == txtMetaCat)
            {
                return;
            }
            if (Char.IsNumber(e.KeyChar) == true)
            {
                switch (txt.TextLength)
                {
                    case 0:
                        txt.Text = "";
                        break;
                    case 2:
                        txt.Text = txt.Text + "/";
                        txt.SelectionStart = 4;
                        break;
                    case 5:
                        txt.Text = txt.Text + "/";
                        txt.SelectionStart = 9;
                        break;
                }
            }
            if (Char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static bool IsDate(Object obj)
        {
            string strDate = obj.ToString();
            try
            {
                DateTime dt = DateTime.Parse(strDate);
                if (dt != DateTime.MinValue && dt != DateTime.MaxValue)
                    return true;
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void txtValidaData(TextBox txt)
        {
            if (txt.Text != "")
            {
                if (IsDate(txt.Text) == false)
                {
                    MFMessageBox.Show("Data Inválida, informe uma data Válida! ");
                    txt.Focus();
                }
                return;
            }
            else
            {
                return;
            }

        }

        private void ConverterDados(Categoria_Meta categoriaMeta)
        {
            categoriaMeta.Descricao = txtDescricao.Text;
            categoriaMeta.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
            categoriaMeta.FaturaCartao = Convert.ToBoolean(chkFatura.CheckState);
            categoriaMeta.UserLanc = Convert.ToInt32(txtuserlanc.Text);
            if (txtdatalanc.Text == "  /  /       :  :")
            {
                categoriaMeta.DtLanc = DateTime.Now;
            }
            else
            {
                categoriaMeta.DtLanc = Convert.ToDateTime(txtdatalanc.Text);
            }

            if (txtdataalt.Text == "  /  /       :  :")
            {
                categoriaMeta.DtAlt = DateTime.Now;
            }
            else
            {
                categoriaMeta.DtAlt = Convert.ToDateTime(txtdataalt.Text);

            }
            //categoriaMeta.DtLanc = Convert.ToDateTime(txtdatalanc.Text);
            categoriaMeta.UserAlt = Convert.ToInt32(txtuseralt.Text);
            //categoriaMeta.DtAlt = Convert.ToDateTime(txtdataalt.Text);
            categoriaMeta.NumRecor = Convert.ToInt32(lblNumRecor.Text);

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                SequenceIdCat(categoriaMeta);
                categoriaMeta.IdCat = categoriaMeta.SeqIdCat;
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                categoriaMeta.IdCat = Convert.ToInt32(txtCodigo.Text);
                categoriaMeta.CodCat = categoriaMeta.IdCat;
                categoriaMeta.CodEmpr = Convert.ToInt32(cmbEmprPad.SelectedValue?.ToString());
                if (!string.IsNullOrEmpty(txtMetaCat.Text) && txtDataMetaCat.Text != null)
                {
                    //if (txtMetaCat.Text != "0,00")
                    //{
                        categoriaMeta.IdMeta = IdMetaSelecionada;
                        categoriaMeta.ValorMeta = Convert.ToDouble(txtMetaCat.Text);
                        categoriaMeta.DataMeta = Convert.ToDateTime(txtDataMetaCat.Text);
                        categoriaMeta.UserLancMeta = frmLogin.CodUserLogado;
                        categoriaMeta.DtLancMeta = DateTime.Now;
                        categoriaMeta.UserAltMeta = frmLogin.CodEmprLogada;
                        categoriaMeta.DtAltMeta = categoriaMeta.DtLancMeta;
                        categoriaMeta.NumRecor = Convert.ToInt32(lblNumRecor.Text);

                        if (!string.IsNullOrEmpty(txtIdVinculo.Text))
                        {
                            categoriaMeta.IdRecor = Convert.ToInt32(txtIdVinculo.Text);
                        }
                        else
                        {
                            categoriaMeta.IdRecor = 0;
                        }
                    //}
                }
            }
        }

        private void InserirAlterar(Categoria_Meta categoriaMeta)
        {
            // ################ verificar forma de chamar a Sequencence somente no final da Transação#########################
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            var categoria_N = new Categoria_N(cx);
            cx.Conectar();
            cx.IniciarTransacao();
            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                if (txtDescricao.Text == "")
                {
                    MFMessageBox.Show("Obrigatório o preenchimento do campo Descrição.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtDescricao.Focus();
                    cx.TerminarTransacao();
                    return;
                }
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;

                try
                {
                    ConverterDados(categoriaMeta);
                    categoria_N.Inserir(categoriaMeta);
                    MFMessageBox.Show("Registro inserido com sucesso. Código: " + categoriaMeta.IdCat.ToString());
                    cx.TerminarTransacao();
                    CarregarTela(categoriaMeta);
                    txtMetaCat.Enabled = true;
                    txtDataMetaCat.Enabled = true;
                    txtQtdeRecor.Enabled = true;
                    btnIncluirMeta.Enabled = true;
                    btnRemover.Enabled = true;
                    //this.DialogResult = DialogResult.Yes;
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível inserir o registro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                    cx.CancelarTransacao();
                }
                finally
                {
                    cx.Desconectar();
                }
            }
            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                try
                {
                    ConverterDados(categoriaMeta);
                    if (!String.IsNullOrEmpty(txtMetaCat.Text) && txtDataMetaCat.Text != null)
                    {
                        if (IdMetaSelecionada > 0 /*&& ValorOriginal != categoriaMeta.ValorMeta*/)
                        {

                            if (IdMetaSelecionada > 0 && categoria_N.VerificaMeta(categoriaMeta) == true)
                            {
                                if (categoriaMeta.NumRecor > 0)
                                {
                                    DialogResult resultado = MFMessageBox.Show("Deseja alterar metas da categoria para os próximos meses cadastrados?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                                    if (resultado == DialogResult.No)
                                    {
                                        categoriaMeta.AlterarRecor = 0;
                                    }
                                    else
                                    {
                                        categoriaMeta.AlterarRecor = 1;
                                    }
                                }
                                categoriaMeta.UserAltMeta = frmLogin.CodUserLogado;
                                categoriaMeta.DtAltMeta = DateTime.Now;
                                categoria_N.Alterar(categoriaMeta);
                                MFMessageBox.Show("Meta alterado com sucesso!");
                                cx.TerminarTransacao();
                                this.DialogResult = DialogResult.Yes;
                                return;
                            }
                            //else
                            //{
                            //    MFMessageBox.Show("Meta não encontrada para alteração !", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            //    return;
                            //}
                        }

                        if (categoria_N.VerificaMetaCatMes(categoriaMeta) == true)
                        {
                            MFMessageBox.Show("Já existe valor cadastrado como meta para o mês informando, informe outro mês ou altere o registro já cadastrado! ", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            cx.CancelarTransacao();
                            cx.Desconectar();
                            return;
                        }

                        if (string.IsNullOrEmpty(txtQtdeRecor.Text))
                        {
                            categoriaMeta.QtdeRecor = 0;
                        }
                        else
                        {
                            categoriaMeta.QtdeRecor = Convert.ToInt32(txtQtdeRecor.Text);
                        }


                        if (categoriaMeta.QtdeRecor > 0)
                        {
                            DateTime dataVencimento = Convert.ToDateTime(txtDataMetaCat.Text);
#pragma warning disable CS0168 // A variável foi declarada, mas nunca foi usada
                            DateTime dataVencimentoRecor;
#pragma warning restore CS0168 // A variável foi declarada, mas nunca foi usada
                            DateTime novaDataVencimentoRecor;
                            double valorTotal = Convert.ToDouble(txtMetaCat.Text);
                            int totalParcelas = categoriaMeta.QtdeRecor;

#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
                            int iniciorecor = 0;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
                            int contador = 0;
                            SequenceIdRecor(categoriaMeta);

                            for (int i = 0; i < totalParcelas; i++)
                            {
                                contador++;
                                //lancamentoDespesa.ValDesp = string.Format("{0:F}", (valorTotal));
                                categoriaMeta.ValorMeta = valorTotal;
                                categoriaMeta.NumRecor = contador;
                                if (contador == 1)
                                {
                                    categoriaMeta.DataMeta = dataVencimento;
                                }
                                else
                                {
                                    novaDataVencimentoRecor = dataVencimento.AddMonths(contador - 1);
                                    categoriaMeta.DataMeta = novaDataVencimentoRecor;
                                }

                                SequenceIdMeta(categoriaMeta);
                                categoriaMeta.IdMeta = categoriaMeta.SeqIdMeta;
                                categoriaMeta.UserLancMeta = frmLogin.CodUserLogado;
                                categoriaMeta.DtLancMeta = DateTime.Now;
                                categoriaMeta.UserAltMeta = frmLogin.CodUserLogado;
                                categoriaMeta.DtAltMeta = categoriaMeta.DtLancMeta;
                                categoria_N.Inserir(categoriaMeta);

                            }
                            cx.TerminarTransacao();
                            MFMessageBox.Show("Meta inserida com sucesso!");
                        }
                        else
                        {
                            SequenceIdMeta(categoriaMeta);
                            categoriaMeta.IdMeta = categoriaMeta.SeqIdMeta;
                            categoriaMeta.UserLancMeta = frmLogin.CodUserLogado;
                            categoriaMeta.DtLancMeta = DateTime.Now;
                            categoriaMeta.UserAltMeta = frmLogin.CodUserLogado;
                            categoriaMeta.DtAltMeta = categoriaMeta.DtLancMeta;
                            categoria_N.Inserir(categoriaMeta);
                            cx.TerminarTransacao();
                            MFMessageBox.Show("Meta inserida com sucesso!");
                        }
                        tipoRegistro = 1;
                    }

                    else
                    {
                        categoriaMeta.AlterarRecor = 0;
                        categoria_N.Alterar(categoriaMeta);
                        cx.TerminarTransacao();
                        MFMessageBox.Show("Registro alterado com sucesso. Código: " + categoriaMeta.IdCat.ToString());
                    }

                    this.DialogResult = DialogResult.Yes;
                }
                catch (Exception ex)
                {
                    MFMessageBox.Show("Não foi possível alterar o registro. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.No;
                    cx.CancelarTransacao();
                }
                finally
                {
                    cx.Desconectar();
                }
            }
        }

        private bool ValidaDadosMeta()
        {
            if (String.IsNullOrEmpty(txtMetaCat.Text))
            {
                MFMessageBox.Show("Campo Valor Meta não preenchido, verifique !");
                return true;
            }

            if (String.IsNullOrEmpty(txtDataMetaCat.Text))
            {
                MFMessageBox.Show("Campo Data Meta não preenchido, verifique !");
                return true;
            }
            return false;
        }

        private void Gravar()
        {
            dataHora = DateTime.Now;

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir && !string.IsNullOrEmpty(txtCodigo.Text) && !string.IsNullOrEmpty(txtDescricao.Text))
            {
                Categoria_Meta categoriaMeta = new Categoria_Meta();
                categoriaMeta.CodCat = Convert.ToInt32(txtCodigo.Text);
                categoriaMeta.Descricao = txtDescricao.Text;
                categoriaMeta.Ativo = Convert.ToBoolean(chkAtivo.CheckState);
                categoriaMeta.FaturaCartao = Convert.ToBoolean(chkFatura.CheckState);
                categoriaMeta.UserLanc = Convert.ToInt32(txtuserlanc.Text);
                categoriaMeta.DtLanc = Convert.ToDateTime(txtdatalanc.Text);
                categoriaMeta.UserAlt = Convert.ToInt32(txtuseralt.Text);
                categoriaMeta.DtAlt = Convert.ToDateTime(txtdataalt.Text);
                categoriaMeta.CodEmpr = Convert.ToInt32(cmbEmprPad.SelectedValue?.ToString());
                _ = new frmCategoriaCadastrar(AcaoNaTela.Alterar, null, categoriaMeta, conexao);
                acaoNaTelaSelecionada = AcaoNaTela.Alterar;
            }

            if (acaoNaTelaSelecionada == AcaoNaTela.Inserir)
            {
                txtdatalanc.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                txtdataalt.Text = txtdatalanc.Text;
                Categoria_Meta categoriaMeta = new Categoria_Meta();
                InserirAlterar(categoriaMeta);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Alterar)
            {
                Categoria_Meta categoriaMeta = new Categoria_Meta();
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InserirAlterar(categoriaMeta);
            }

            else if (acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                Categoria_Meta categoriaMeta = new Categoria_Meta();
                txtdatalanc.Text = txtdatalanc.Text;
                txtdataalt.Text = dataHora.ToShortDateString() + dataHora.ToLongTimeString();
                InserirAlterar(categoriaMeta);
            }
            ValorOriginal = 0;
        }

        private void Cancelar()
        {
            if (txtDescricao.Text != "" && btnCancelar.Text != "       Fechar")
            {
                DialogResult resultado = MFMessageBox.Show("Os dados informados não foram salvos, deseja sair da tela?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.No)
                {
                    return;
                }

                else
                {
                    ValorOriginal = 0;
                    Close();
                    this.DialogResult = DialogResult.No;
                }
            }

            else
            {
                ValorOriginal = 0;
                Close();
                this.DialogResult = DialogResult.No;
            }
        }

        private void RemoverMeta()
        {
            Categoria_Meta categoriaMeta = new Categoria_Meta();
            var categoria_N = new Categoria_N(conexao);

            if (IdMetaSelecionada > 0)
            {
                try
                {
                    categoriaMeta.IdMeta = IdMetaSelecionada;
                    categoriaMeta.IdCat = Convert.ToInt32(txtCodigo.Text);
                    categoriaMeta.CodEmpr = Convert.ToInt32(cmbEmprPad.SelectedValue?.ToString());
                    categoriaMeta.NumRecor = Convert.ToInt32(lblNumRecor.Text);
                    categoriaMeta.IdRecor = Convert.ToInt32(txtIdVinculo.Text);
                    categoriaMeta.DataMeta = Convert.ToDateTime(txtDataMetaCat.Text);

                    if (categoriaMeta.NumRecor > 0)
                    {
                        DialogResult resultado = MFMessageBox.Show("Deseja excluir metas da categoria para os próximos meses cadastrados?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (resultado == DialogResult.No)
                        {
                            categoriaMeta.AlterarRecor = 0;
                        }
                        else
                        {
                            categoriaMeta.AlterarRecor = 1;
                        }
                    }
                    else
                    {
                        DialogResult resultado = MFMessageBox.Show("Tem certeza que deseja excluir o registro?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (resultado == DialogResult.No)
                        {
                            return;
                        }
                        else
                        {
                            categoriaMeta.AlterarRecor = 0;
                        }
                    }

                    categoria_N.ExcluirMeta(categoriaMeta);
                    MFMessageBox.Show("Meta excluída com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtDataMetaCat.Text = "";
                    txtMetaCat.Text = "";
                    txtQtdeRecor.Text = "";
                    lblNumRecor.Text = "0";
                    IdMetaSelecionada = 0;
                    ValorOriginal = 0;
                    txtMetaCat.Enabled = true;
                    txtDataMetaCat.Enabled = true;
                    txtQtdeRecor.Enabled = true;
                    btnIncluirMeta.Enabled = true;
                    btnRemover.Enabled = true;
                    //CarregarTela(categoriaMeta);

                    BuscarMeta(categoriaMeta);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                MFMessageBox.Show("Selecione um registro para exclusão !");

                return;
            }
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            Gravar();
        }

        private void btnIncluirMeta_Click(object sender, EventArgs e)
        {
            if (ValidaDadosMeta() == false)
            {
                //Criar variavel para distinguir inclusão de meta e salvar categoria
                Gravar();
            }

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cancelar();
        }

        private void frmCategoriaCadastrar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                Gravar();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Cancelar();
            }
        }

        private void dataGridMeta_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            SelecaoRegistro();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            RemoverMeta();
        }

        private void txtMetaCat_TextChanged(object sender, EventArgs e)
        {
            FormataMoeda formataMoeda = new FormataMoeda();
            formataMoeda.TextBoxMoeda(txtMetaCat);
        }

        private void txtDataMetaCat_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtData(sender, e, txtDataMetaCat);
        }

        private void txtDataMetaCat_Leave(object sender, EventArgs e)
        {
            txtValidaData(txtDataMetaCat);
        }

        private void cmbEmprPad_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCodigo.Text) && Convert.ToInt32(txtCodigo.Text) > 0)
            {
                Categoria_Meta categorariaAlteracao = new Categoria_Meta();
                ConverterDados(categorariaAlteracao);
                BuscarMeta(categorariaAlteracao);
            }

        }

        private void chkTodos_CheckedChanged(object sender, EventArgs e)
        {
                if (chkTodos.Checked == true)
                    recarregarCategoria.CarregarTodos = true;

                else
                    recarregarCategoria.CarregarTodos = false;

                BuscarMeta(recarregarCategoria);           
        }
    }
}

using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmSelecionarObjInv : Form
    {
        public ObjetivoInv objetivoInvSelecionado { get; set; }
        private ConexaoDados conexao;
        public frmSelecionarObjInv(AcaoNaTela acaoNaTela, ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
            if (acaoNaTela == AcaoNaTela.Null)
            {
                chkAtivo.Visible = false;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                ActiveControl = txtPesquisar;
            }
        }

        //public void CarregarTela()
        //{
        //    CarregaEmpresa();
        //    cmbEmprPad.Text = frmLogin.AbrevEmprLogada;
        //    cmbEmprPad.SelectedValue = frmLogin.CodEmprLogada;
        //    cmbEmprPad.BackColor = Color.White;
        //}

        private void CarregaDataGrid(ObjetivoInv_C objetivoInv_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = objetivoInv_C;
            //dataGrid.Update();
            //dataGrid.Refresh();
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdObjInv", "ObjDesc", "ObjVlr", "ObjVlrAtual", "ObjDataLimite",  "Ativo", "CodEmpr", "AbrevEmpr" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Valor Objetivo", "Valor Liq. Investido", "Data Limite",  "Ativo", "Cod. Empr", "Empresa" });
            this.dataGrid.Columns[2].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[3].DefaultCellStyle.Format = "c2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 80, 250, 130, 160, 110, 80, 110, 130 });
        }


        private void CarregaDados(int ativo)
        {
            var objetivoInv_N = new ObjetivoInv_N(conexao);
            var objetivoInv_C = new ObjetivoInv_C();
            int codigoDigitado;
            int empresaCarregada;
            int? codigoNull = null;
            string descricaoNull = null;

            int codEmpresa = 0;
            if (int.TryParse(cmbEmprPad.SelectedValue?.ToString(), out empresaCarregada) == true)
            {
                codEmpresa = empresaCarregada;
            }
            else
            {
                codEmpresa = frmLogin.CodEmprLogada;
            }


            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                objetivoInv_C = objetivoInv_N.CarregaDados(codigoDigitado, descricaoNull, ativo, codEmpresa);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);


                objetivoInv_C = objetivoInv_N.CarregaDados(codigoNull, novoTexto, ativo, codEmpresa);
            }
            if (frmLogin.CodPerfilLogado == 0)
            {
                cmbEmprPad.Enabled = false;
                cmbEmprPad.BackColor = Color.White;
            }
            CarregaDataGrid(objetivoInv_C);
            CalcularValores();
            txtPesquisar.Focus();
        }

        private void CalcularValores()
        {
            double totalObjetivos = 0;
            double totalInvestido = 0;
            _ = new FormataMoeda();
            foreach (DataGridViewRow linha in dataGrid.Rows)
            {
                totalObjetivos += Convert.ToDouble(linha.Cells[2].Value);
                totalInvestido += Convert.ToDouble(linha.Cells[3].Value);

                if (totalObjetivos > 0)
                {
                    txtTotalObj.Text = totalObjetivos.ToString();
                    FormataTextMoney.ToMoney(txtTotalObj, "C2");
                }

                if (totalInvestido > 0)
                {
                    txtTotalInv.Text = totalInvestido.ToString();
                    FormataTextMoney.ToMoney(txtTotalInv, "C2");
                }
            }

            if (totalObjetivos == 0)
            {
                txtTotalObj.Text = "R$ 0,00";
            }

            if (totalInvestido == 0)
            {
                txtTotalInv.Text = "R$ 0,00";
            }
        }

        private void Status()
        {
            int listarAtivos;
            if (chkAtivo.Checked == true)
                listarAtivos = 0;
            else
                listarAtivos = 1;
            CarregaDados(listarAtivos);
        }

        private void Novo()
        {
            FrmCadastroObjetivoInv cadastroObjetivoInv = new FrmCadastroObjetivoInv(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastroObjetivoInv.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                Status();
            }
        }

        private void Alterar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            ObjetivoInv ObjetivoInvSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ObjetivoInv);
            FrmCadastroObjetivoInv objetivoInvAlterar = new FrmCadastroObjetivoInv(AcaoNaTela.Alterar, ObjetivoInvSelecionado, conexao);
            DialogResult dialogResult = objetivoInvAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = ObjetivoInvSelecionado.IdObjInv.ToString();
                Status();
            }
        }

        private void Excluir()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            DialogResult resultado = MFMessageBox.Show("Tem certeza que deseja excluir o registro?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.No)
            {
                return;
            }
            ObjetivoInv ObjetivoInvSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ObjetivoInv);
            try
            {
                new ObjetivoInv_N(conexao).Excluir(ObjetivoInvSelecionado);
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPesquisar.Clear();
                Status();
            }
            catch (Exception ex)
            {
                MFMessageBox.Show("Não foi possível excluir. Detalhes: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Consultar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            ObjetivoInv objetivoInvSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ObjetivoInv);
            FrmCadastroObjetivoInv CorretoraConsultar = new FrmCadastroObjetivoInv(AcaoNaTela.Consultar, objetivoInvSelecionado, conexao);
            CorretoraConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            objetivoInvSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as ObjetivoInv);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Status();
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            Novo();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            Alterar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Excluir();
        }

        private void btnCosultar_Click(object sender, EventArgs e)
        {
            Consultar();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {

        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarObjInv_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            var usuario_N = new Usuario_N(new ConexaoDados(DadosDaConexao.StringDaConexao));
            cmbEmprPad.DataSource = usuario_N.CarregaEmpresa();
            cmbEmprPad.DisplayMember = "Abrev_Empr";
            cmbEmprPad.ValueMember = "Cod_Empr";
            cmbEmprPad.Text = frmLogin.AbrevEmprLogada;
            cmbEmprPad.SelectedValue = frmLogin.CodEmprLogada.ToString();
            int ativo = 1;
            CarregaDados(ativo);

        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarObjInv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                Novo();
            }

            if (e.KeyCode == Keys.F3)
            {
                Alterar();
            }

            if (e.KeyCode == Keys.F4)
            {
                Excluir();
            }

            if (e.KeyCode == Keys.F5)
            {
                Consultar();
            }

            if (e.KeyCode == Keys.F6)
            {
                MFMessageBox.Show("Imprimir");
            }

            if (e.KeyCode == Keys.F7)
            {
                //CarregaDados();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void cmbEmprPad_SelectedIndexChanged(object sender, EventArgs e)
        {
            Status();
        }
    }
}

using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;
using F_Aplicacao.Forms.Forms_Exec;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace F_Aplicacao.Forms.Forms_Consultas
{
    public partial class frmSelecionarEmpresa : Form
    {
        public Empresa empresaSelecionada { get; set; }
        private ConexaoDados conexao;
        public frmSelecionarEmpresa(AcaoNaTela acaoNaTela, ConexaoDados cx)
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

        private void CarregaDataGrid(Empresa_C empresa_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = empresa_C;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "CodEmpr", "DescEmpr", "AbrevEmpr", "Ativo" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Abreviação", "Ativo" });
            this.dataGrid.Columns[2].DefaultCellStyle.Format = "c2";
            this.dataGrid.Columns[3].DefaultCellStyle.Format = "c2";
            formataGridView.DefinirLarguraColunas(new List<int>() { 100, 260, 150, 130 });
        }

        private void CarregaDados(int ativo)
        {
            var empresa_N = new Empresa_N(conexao);
            var empresa_C = new Empresa_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                empresa_C = empresa_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);
                empresa_C = empresa_N.CarregaDados(codigoNull, novoTexto, ativo);
            }
            CarregaDataGrid(empresa_C);
            txtPesquisar.Focus();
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
            frmCadastroEmpresa cadastroObjetivoInv = new frmCadastroEmpresa(AcaoNaTela.Inserir, null, conexao);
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
            Empresa EmpresaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Empresa);
            frmCadastroEmpresa cadastroEmpresaAlterar = new frmCadastroEmpresa(AcaoNaTela.Alterar, EmpresaSelecionada, conexao);
            DialogResult dialogResult = cadastroEmpresaAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = EmpresaSelecionada.CodEmpr.ToString();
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
            Empresa EmpresaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Empresa);
            try
            {
                new Empresa_N(conexao).Excluir(EmpresaSelecionada);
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
            Empresa empresaSelecioanda = (dataGrid.SelectedRows[0].DataBoundItem as Empresa);
            frmCadastroEmpresa empresaConsultar = new frmCadastroEmpresa(AcaoNaTela.Consultar, empresaSelecioanda, conexao);
            empresaConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            empresaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Empresa);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            Status();
        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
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
        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void frmSelecionarEmpresa_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            int ativo = 1;
            CarregaDados(ativo);
        }

        private void frmSelecionarEmpresa_KeyDown(object sender, KeyEventArgs e)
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

    }
}

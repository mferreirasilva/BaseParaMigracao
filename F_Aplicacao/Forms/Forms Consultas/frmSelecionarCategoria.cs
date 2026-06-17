using System;
using System.Collections.Generic;
using System.Windows.Forms;
using C_Negocios;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class FrmSelecionarCategoria : Form
    {

        public Categoria categoriaSelecionada { get; set; }
        private ConexaoDados conexao;

        public FrmSelecionarCategoria(AcaoNaTela acaoNaTela, ConexaoDados cx)
        {
            this.conexao = cx;
            InitializeComponent();
            if (acaoNaTela == AcaoNaTela.Null)
            {
                chkAtivo.Visible = false;
            }

            else if (acaoNaTela == AcaoNaTela.Consultar)
            {
                ActiveControl = txtPesquisar;
            }
        }

        private void CarregaDataGrid(Categoria_Meta_C categoria_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = categoria_C;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdCat", "Descricao", "Ativo", "FaturaCartao" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Ativo", "Fatura Cartao"});
            formataGridView.DefinirLarguraColunas(new List<int>() { 80, 465, 80, 110 });
        }


        private void CarregaDados(int ativo)
        {
            var categoria_N = new Categoria_N(conexao);
            _ = new Categoria_Meta_C();
            int? codigoNull = null;
            string descricaoNull = null;
            Categoria_Meta_C categoriaMeta_C;
            if (int.TryParse(txtPesquisar.Text, out int codigoDigitado) == true)
            {
                categoriaMeta_C = categoria_N.CarregaDados(codigoDigitado, descricaoNull, ativo);
            }

            else
            {
                categoriaMeta_C = categoria_N.CarregaDados(codigoNull, txtPesquisar.Text, ativo);
            }
            CarregaDataGrid(categoriaMeta_C);
            txtPesquisar.Focus();
        }

        private void Novo()
        {
            frmCategoriaCadastrar CategoriaCadastrar = new frmCategoriaCadastrar(AcaoNaTela.Inserir, null, null, conexao);
            DialogResult dialogResult = CategoriaCadastrar.ShowDialog();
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
            Categoria categoriaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Categoria);
            Categoria_Meta categoriaMetaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Categoria_Meta);
            frmCategoriaCadastrar CategoriaAlterar = new frmCategoriaCadastrar(AcaoNaTela.Alterar, categoriaSelecionada, categoriaMetaSelecionada, conexao);
            DialogResult dialogResult = CategoriaAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = categoriaSelecionada.IdCat.ToString();
                Status();
            }
        }

        private void Excluir()
        {
            Categoria_N categoria_N = new Categoria_N(conexao);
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
            /*
            DialogResult resultadoMeta = MFMessageBox.Show("Foram encontratos lançamentos de despesa utilizando meta dessa categota, deseja seguircom a exclusão registro?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
           
            if (resultadoMeta == DialogResult.No)
            {
                return;
            }
            */

            Categoria_Meta categoriaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Categoria_Meta);
            try
            {
                categoria_N.Excluir(categoriaSelecionada);
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Status();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            txtPesquisar.Clear();
        }

        private void Consultar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Categoria categoriaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Categoria);
            frmCategoriaCadastrar CategoriaConsultar = new frmCategoriaCadastrar(AcaoNaTela.Consultar, categoriaSelecionada, null, conexao);
            CategoriaConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            categoriaSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as Categoria);
            DialogResult = System.Windows.Forms.DialogResult.OK;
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

        private void frmSelecionarCategoria_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            Status();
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

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.No;
            Close();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void dataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SelecaoRegistro();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
    
        }

        private void txtPesquisar_KeyPress(object sender, KeyPressEventArgs e)
        {
            Status();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            Status();
        }

        private void frmSelecionarCategoria_KeyDown(object sender, KeyEventArgs e)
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
                Status();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }

        private void chkAtivo_CheckedChanged(object sender, EventArgs e)
        {
            Status();
        }
    }
}

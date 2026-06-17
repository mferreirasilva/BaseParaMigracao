using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C_Objeto_Transferencia;
using C_Negocios;
using C_Acesso_a_Dados;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmSelecionarComprador : Form
    {
        public Comprador compradorSelecionado { get; set; }
        private ConexaoDados conexao;

        public frmSelecionarComprador(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void CarregaDataGrid(Comprador_C comprador_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = comprador_C;
            //dataGrid.Update();
            //dataGrid.Refresh();
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdComp", "NomComp" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 100, 653 });
        }

        private void CarregaDados()
        {
            var comprador_N = new Comprador_N(conexao);
            var comprador_C = new Comprador_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                comprador_C = comprador_N.CarregaDados(codigoDigitado, descricaoNull);
            }
            else
            {
                string novoTexto = txtPesquisar.Text;
                RemoveAcentuacao removeAcentuacao = new RemoveAcentuacao();
                removeAcentuacao.RemoveAcentos(novoTexto);
                comprador_C = comprador_N.CarregaDados(codigoNull, novoTexto);
            }
            CarregaDataGrid(comprador_C);
            txtPesquisar.Focus();
        }

        private void Novo()
        {
            frmCadastroComprador cadastroComprador = new frmCadastroComprador(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = cadastroComprador.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                CarregaDados();
            }
        }

        private void Alterar()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Comprador compradorSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Comprador);
            frmCadastroComprador compradorAlterar = new frmCadastroComprador(AcaoNaTela.Alterar, compradorSelecionado, conexao);
            DialogResult dialogResult = compradorAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                txtPesquisar.Text = compradorSelecionado.IdComp.ToString();
                CarregaDados();          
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
            Comprador compradorSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Comprador);        
            try
            {
                new Comprador_N(conexao).Excluir(compradorSelecionado);
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPesquisar.Clear();
                CarregaDados();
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
            Comprador compradorSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Comprador);
            frmCadastroComprador compradorConsultar = new frmCadastroComprador(AcaoNaTela.Consultar, compradorSelecionado, conexao);
            compradorConsultar.ShowDialog();
        }

        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            compradorSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Comprador);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            CarregaDados();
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
            //MFMessageBox.Show("Imprimir");
            frmImpComprador f = new frmImpComprador(conexao);
            f.ShowDialog();
            
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.No;
            Close();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void frmSelecionarComprador_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            CarregaDados();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void dataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            SelecaoRegistro();
        }

        private void frmSelecionarComprador_KeyDown(object sender, KeyEventArgs e)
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
                CarregaDados();
            }

            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}

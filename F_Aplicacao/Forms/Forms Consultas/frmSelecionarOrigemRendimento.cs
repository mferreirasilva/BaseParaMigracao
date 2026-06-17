using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using C_Acesso_a_Dados;
using C_Negocios;
using C_Objeto_Transferencia;
using F_Aplicacao.Classes;

namespace F_Aplicacao
{
    public partial class frmSelecionarOrigemRendimento : Form
    {
        public OrigemRendimento origemRendimentoSelecionada { get; set; }
        private ConexaoDados conexao;

        public frmSelecionarOrigemRendimento(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void frmSelecionarOrigemRendimento_Load(object sender, EventArgs e)
        {
            CarregaDados();
            ActiveControl = txtPesquisar;
        }

        private void CarregaDataGrid(OrigemRendimento_C origemRendimento_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = origemRendimento_C;
            var formataGridView = new FormataGridView(dataGrid);
            formataGridView.DefinirVisibilidade(new List<string>() { "IdOri", "OriRend", "NomBenef" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Descrição", "Beneficiário" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 100, 500, 153 });
        }

        private void CarregaDados()
        {
            OrigemRendimento_N origemRendimento_N = new OrigemRendimento_N(conexao);
            OrigemRendimento_C origemRendimento_C = new OrigemRendimento_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;
            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                origemRendimento_C = origemRendimento_N.CarregaDados(codigoDigitado, descricaoNull);
                CarregaDataGrid(origemRendimento_C);
            }

            else
            {
                origemRendimento_C = origemRendimento_N.CarregaDados(codigoNull, txtPesquisar.Text);
                CarregaDataGrid(origemRendimento_C);
            }
            txtPesquisar.Focus();
        }

        //Utilizado quando outra tela acessa a Grid de despesa
        private void SelecaoRegistro()
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            origemRendimentoSelecionada = (dataGrid.SelectedRows[0].DataBoundItem as OrigemRendimento);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }
       
        private void RegistroSelecionado(AcaoNaTela acaoNaTelaSelecionada)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MFMessageBox.Show("Nenhum registro selecionado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            OrigemRendimento origemRendimento = (dataGrid.SelectedRows[0].DataBoundItem as OrigemRendimento);
            frmCadastroOrigemRendimento frmLancamentoDespesa = new frmCadastroOrigemRendimento(acaoNaTelaSelecionada, origemRendimento, conexao);
            DialogResult dialogResult = frmLancamentoDespesa.ShowDialog();
            if (dialogResult == DialogResult.Yes || acaoNaTelaSelecionada == AcaoNaTela.Alterar || acaoNaTelaSelecionada == AcaoNaTela.Excluir)
            {
                CarregaDados();
            }
        }

        private void Consultar()
        {
            RegistroSelecionado(AcaoNaTela.Consultar);
        }

        private void Alterar()
        {
            RegistroSelecionado(AcaoNaTela.Alterar);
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
            var origemRendimentoSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as OrigemRendimento);
            try
            {
                new OrigemRendimento_N(conexao).Excluir(Convert.ToInt32(origemRendimentoSelecionado.IdOri));
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregaDados();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            txtPesquisar.Clear();
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            frmCadastroOrigemRendimento origemRendimento = new frmCadastroOrigemRendimento(AcaoNaTela.Inserir, null, conexao);
            DialogResult dialogResult = origemRendimento.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                CarregaDados();
            }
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
            MFMessageBox.Show("Relatório não implementado!");
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSelecionar_Click(object sender, EventArgs e)
        {
            SelecaoRegistro();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }
    }

}

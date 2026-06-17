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
    public partial class frmSelecionarUsuario : Form
    {
        private ConexaoDados conexao;
        public frmSelecionarUsuario(ConexaoDados cx)
        {
            InitializeComponent();
            this.conexao = cx;
        }

        private void CarregaDataGrid(Usuario_C usuario_C)
        {
            dataGrid.DataSource = null;
            dataGrid.DataSource = usuario_C;
            FormataGridView formataGridView = new FormataGridView(dataGrid);
            dataGrid.Columns.Remove("SenhaUser");
            formataGridView.DefinirVisibilidade(new List<string>() { "IdUser", "NomeUser", "LoginUser", "CodPerfil", "Perfil", "CodEmpr", "AbrevEmpr", "StatusUser" });
            formataGridView.DefinirCabecalhos(new List<string>() { "Código", "Nome", "Login", "Cod. Perfil", "Perfil", "Cod. Empr", "Abreviação Empr.", "Ativo" });
            formataGridView.DefinirLarguraColunas(new List<int>() { 80, 150, 150, 120, 127, 80, 150, 60 });
        }

        private void CarregaDados()
        {
            var usuario_N = new Usuario_N(conexao);
            var usuario_C = new Usuario_C();
            int codigoDigitado;
            int? codigoNull = null;
            string descricaoNull = null;

            if (int.TryParse(txtPesquisar.Text, out codigoDigitado) == true)
            {
                usuario_C = usuario_N.CarregaDados(codigoDigitado, descricaoNull);
            }

            else
            {
                usuario_C = usuario_N.CarregaDados(codigoNull, txtPesquisar.Text);
            }
            CarregaDataGrid(usuario_C);
            txtPesquisar.Focus();
        }

        private void Novo()
        {
            var usuarioCadastrar = new frmCadastroUsuario(AcaoNaTela.Inserir, null,conexao);
            DialogResult dialogResult = usuarioCadastrar.ShowDialog();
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
            Usuario usuarioSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Usuario);
            frmCadastroUsuario UsuarioAlterar = new frmCadastroUsuario(AcaoNaTela.Alterar, usuarioSelecionado, conexao);
            DialogResult dialogResult = UsuarioAlterar.ShowDialog();
            if (dialogResult == DialogResult.Yes)
            {
                CarregaDados();
                txtPesquisar.Text = "";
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

            var usuarioSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Usuario);
            var usuario_N = new Usuario_N(conexao);
           

            try
            {
                usuario_N.Excluir(usuarioSelecionado);
                MFMessageBox.Show("Registro excluído com sucesso.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPesquisar.Clear();
                CarregaDados();
            }
            catch(Exception ex)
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
            Usuario usuarioSelecionado = (dataGrid.SelectedRows[0].DataBoundItem as Usuario);
            frmCadastroUsuario UsuarioConsultar = new frmCadastroUsuario(AcaoNaTela.Consultar, usuarioSelecionado, conexao);
            UsuarioConsultar.ShowDialog();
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
            MFMessageBox.Show("Imprimir");
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmSelecionarUsuario_Load(object sender, EventArgs e)
        {
            txtPesquisar.MaxLength = 40;
            CarregaDados();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void frmSelecionarUsuario_KeyDown(object sender, KeyEventArgs e)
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
                MFMessageBox.Show("Imprimir.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

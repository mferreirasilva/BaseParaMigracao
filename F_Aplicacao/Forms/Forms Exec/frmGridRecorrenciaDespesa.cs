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
using System.Data.SqlClient;
namespace F_Aplicacao
{
    public partial class frmGridRecorrenciaDespesa : Form
    {
        public Parcelas parcelasSelecionadas { get; set; }
        public frmGridRecorrenciaDespesa()
        {
            InitializeComponent();
        }

        private void txtValor_TextChanged(object sender, EventArgs e)
        {

        }

        private void frmGridRecorrenciaDespesa_Load(object sender, EventArgs e)
        {

        }

        private void CalcularParcela(int qtdeParcela)
        {
        //    Parcelas_C lista = new Parcelas_C();
        //    DateTime dataVencimento = txtVenc.Value;
        //    double valorTotal = Convert.ToDouble(txtValor.Text);
        //    int totalParcelas = qtdeParcela;
        //    int contador = 0;
        //    for (int i = 0; i < totalParcelas; i++)
        //    {
        //        contador++;
        //        Parcelas parcelas = new Parcelas();
        //        parcelas.ValDesp = valorTotal / qtdeParcela;
        //        parcelas.NumRecor = contador;
        //        parcelas.IdParc = contador;
        //        parcelas.DataVenc = dataVencimento.AddMonths(contador - 1);
        //        lista.Add(parcelas);
        //        datagridRecorrencia.AutoGenerateColumns = false;
        //        datagridRecorrencia.DataSource = null;
        //        datagridRecorrencia.DataSource = lista;
            //}
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (datagridRecorrencia.SelectedRows.Count > 0)
            {
                SelecaoRegistro();
                Close();
            }
            else
            {
                Close();
            }

        }

        private void btnGerarParcela_Click(object sender, EventArgs e)
        {
            int escolha = Convert.ToInt32(txtQtdeRecor.Text);
            CalcularParcela(escolha);

        }

        private void SelecaoRegistro()
        {
            LancamentoDespesa lancamentoDespesa = (datagridRecorrencia.SelectedRows[0].DataBoundItem as LancamentoDespesa);
            DialogResult = System.Windows.Forms.DialogResult.OK;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao
{
    class FormataGridView
    {
        DataGridView FormatarGrid = null;

        public FormataGridView(DataGridView FormatarGrid)
        {
            this.FormatarGrid = FormatarGrid;
        }


        public void DefinirVisibilidade(List<string> ListaVisibilidade)
        {
            foreach (DataGridViewColumn coluna in FormatarGrid.Columns)
            {
                if (ListaVisibilidade.Contains(coluna.Name))
                    coluna.Visible = true;
                else
                    coluna.Visible = false;
            }
        }


        public void DefinirCabecalhos(List<string> ListaCabecalhos)
        {
            int index = 0;

            foreach (DataGridViewColumn coluna in FormatarGrid.Columns)
            {
                if (coluna.Visible)
                {
                    coluna.HeaderText = ListaCabecalhos[index];
                    index++;
                }
            }
        }

        public void DefinirLarguraColunas(List<int> ListaColunas)
        {
            int index = 0;
            foreach (DataGridViewColumn coluna in FormatarGrid.Columns)
            {
                if (coluna.Visible)
                {
                    //int novaLargura = PorcentagemProporcionalColuna(FormatarGrid.Width, ListaColunas[index]);
                    //coluna.Width = novaLargura;
                    coluna.Width = ListaColunas[index];
                    index++;
                }
            }


        }
        //Para calcular a porcentagem proporcinal da coluna, para distribuição das coluna no tamanho total do grid
        //private int PorcentagemProporcionalColuna(int larguratotalDataGrid, int percentualcoluna)
        //{
        //    return (percentualcoluna *(FormatarGrid.Width-16))/100;
        //}

    }



}

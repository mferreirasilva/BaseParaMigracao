using F_Aplicacao.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace F_Aplicacao
{
    public class FormataMoeda
    {

        public void TextBoxMoeda(TextBox txt)
        {
            string n = String.Empty;
            Double v = 0;
            try
            {
                n = txt.Text.Replace("R$", "").Replace(",", "").Replace(".", "");

                if (n.Equals(""))
                {
                    n = "";
                }
                n = (n.PadLeft(3, '0'));

                if (n.Length > 3 && n.Substring(0, 1) == "0")
                {
                    n = n.Substring(1, n.Length - 1);
                }
                v = Convert.ToDouble(n) / 100;
                txt.Text = String.Format("{0:N}", v);
                txt.SelectionStart = txt.Text.Length;
            }
            catch (Exception ex)
            {
                MFMessageBox.Show("Não foi possível formatar os valores " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        public void TextBocPercentual(TextBox txt)
        {
            string n = String.Empty;
            Double v = 0;
            try
            {
                n = txt.Text.Replace(",", "").Replace(".", "");

                if (n.Equals(""))
                {
                    n = "";
                }
                n = (n.PadLeft(2, '0'));

                if (n.Length > 2 && n.Substring(0, 1) == "0")
                {
                    n = n.Substring(1, n.Length - 1);
                }
                v = Convert.ToDouble(n) / 100;
                txt.Text = String.Format("{0:N}", v);
                txt.SelectionStart = txt.Text.Length;
            }
            catch (Exception ex)
            {
                MFMessageBox.Show(ex.Message, "Não foi possível formatar o percentual");
            }
        }
    }
}

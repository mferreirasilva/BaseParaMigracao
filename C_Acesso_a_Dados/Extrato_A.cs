using System;
using System.Data;
using C_Objeto_Transferencia;
using C_Modelo;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Extrato_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();
#pragma warning disable CS0649 // Campo "Extrato_A.lista" nunca é atribuído e sempre terá seu valor padrão null
        Extrato_L lista;
#pragma warning restore CS0649 // Campo "Extrato_A.lista" nunca é atribuído e sempre terá seu valor padrão null
#pragma warning disable CS0649 // Campo "Extrato_A.extrato" nunca é atribuído e sempre terá seu valor padrão null
        Extrato_M extrato;
#pragma warning restore CS0649 // Campo "Extrato_A.extrato" nunca é atribuído e sempre terá seu valor padrão null

        public Extrato_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public Extrato_L CarregaExtrato()
        {
            strSql.Append(" SELECT ld.ID_Desp, pd.Data_Venc, pd.Data_Pagto, ld.Det_Desp, comp.Nom_Comp, pd.Pag_Rel, pd.Val_Desp,");
            strSql.Append(" pd.Val_Desc, pd.Val_Juros, pd.Val_Pagto1, fp1.Nom_Pagto as Pagto1, pd.Val_Pagto2, fp2.Nom_Pagto as Pagto2, pd.Val_Pagto3,");
            strSql.Append(" fp3.Nom_Pagto as Pagto3, pd.Val_Total, ld.Cod_Cat, ld.Cod_Comp, pd.Cod_Pagto1, pd.Cod_Pagto2, pd.Cod_Pagto3,");
            strSql.Append(" ld.Cod_Desp FROM lancamento_despesa AS ld");
            strSql.Append(" JOIN categoria AS cat ON ld.Cod_Cat = cat.Cod_Cat");
            strSql.Append(" JOIN despesa AS desp ON ld.Cod_Desp = desp.Cod_Desp");
            strSql.Append(" JOIN comprador AS comp ON ld.Cod_Comp = comp.Cod_Comp");
            strSql.Append(" JOIN pagamento as pd ON ld.ID_Desp = pd.Id_Desp");
            strSql.Append(" LEFT JOIN forma_pagamento as fp1 ON pd.Cod_Pagto1 = fp1.Cod_Pagto");
            strSql.Append(" LEFT JOIN forma_pagamento as fp2 ON pd.Cod_Pagto2 = fp2.Cod_Pagto");
            strSql.Append(" LEFT JOIN forma_pagamento as fp3 ON pd.Cod_Pagto3 = fp3.Cod_Pagto");
            //strSql.AppendFormat(" WHERE pd.Data_Pagto BETWEEN '{0}' and '{1}'", extrato_M.DataIniPagto.ToShortDateString(), extrato_M.DataFimPagto.ToShortDateString());
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            //var lista = new Extrato_L();
            //var extrato = new Extrato_M();
            foreach (DataRow linha in dt.Rows)
            {
                extrato.IdDesp = Convert.ToInt32(linha["Id_Desp"]);
                extrato.CodDesp = Convert.ToInt32(linha["Cod_Desp"]);
                extrato.DetDesp = Convert.ToString(linha["Det_Desp"]);
                extrato.CodCat = Convert.ToInt32(linha["Cod_Cat"]);
                extrato.DetDesp = Convert.ToString(linha["Det_Desp"]);
                extrato.CodComp = Convert.ToInt32(linha["Cod_Comp"]);
                extrato.NomComp = Convert.ToString(linha["Nom_Comp"]);
                extrato.PagRel = Convert.ToString(linha["Pag_Rel"]);
                extrato.ValDesc = Convert.ToString(linha["Val_Desc"]);
                extrato.ValJuros = Convert.ToString(linha["Val_Juros"]);
                extrato.ValPagto1 = Convert.ToString(linha["Val_Pagto1"]);
                extrato.ValPagto2 = Convert.ToString(linha["Val_Pagto2"]);
                extrato.ValPagto3 = Convert.ToString(linha["Val_Pagto3"]);
                extrato.ValTotal = Convert.ToString(linha["Val_Total"]);
                extrato.CodPagto1 = Convert.ToInt32(linha["Cod_Pagto1"]);
                extrato.CodPagto2 = Convert.ToInt32(linha["Cod_Pagto2"]);
                extrato.CodPagto3 = Convert.ToInt32(linha["Cod_Pagto3"]);
                extrato.NomPagto1 = Convert.ToString(linha["Pagto1"]);
                extrato.NomPagto2 = Convert.ToString(linha["Pagto2"]);
                extrato.NomPagto3 = Convert.ToString(linha["Pagto3"]);
                extrato.DataPagto = Convert.ToDateTime(linha["Data_Pagto"]);
                extrato.DataVenc = Convert.ToDateTime(linha["Data_Venc"]);
                lista.Add(extrato);
            }
            return lista;
        }

        public Extrato_L CarregaRend()
        {
            strSql.Append(" SELECT lr.ID_Rend, lr.Data_Receb, ori.Ori_Rend, lr.Rend_Desc, comp.Nom_Comp, fp1.Nom_Pagto as Pagto1, rb.Valor_Pagto1, fp2.Nom_Pagto as Pagto2, rb.Valor_Pagto2,");
            strSql.Append(" fp3.Nom_Pagto as Pagto3, rb.Valor_Pagto3, rb.Valor_Receb, lr.Cod_Ori, rb.Cod_Pagto1, rb.Cod_Pagto2, rb.Cod_Pagto3, lr.Cod_Benef FROM lancamento_rendimento as lr");
            strSql.Append(" JOIN origem_rendimento as ori ON (lr.Cod_Ori = ori.Cod_Ori)");
            strSql.Append(" JOIN comprador comp ON (lr.Cod_Benef = comp.Cod_Comp)");
            strSql.Append(" JOIN recebimento rb ON (lr.ID_Rend = rb.Id_Rend)");
            strSql.Append(" LEFT JOIN forma_pagamento as fp1 ON (rb.Cod_Pagto1 = fp1.Cod_Pagto)");
            strSql.Append(" LEFT JOIN forma_pagamento as fp2 ON (rb.Cod_Pagto2 = fp2.Cod_Pagto)");
            strSql.Append(" LEFT JOIN forma_pagamento as fp3 ON (rb.Cod_Pagto3 = fp3.Cod_Pagto)");

            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            foreach (DataRow linha in dt.Rows)
            {
                extrato.IdRend = Convert.ToInt32(linha["Id_Rend"]);
                extrato.DataReceb = Convert.ToDateTime(linha["Data_Receb"]);
                extrato.Benef = Convert.ToString(linha["Nom_Comp"]);
                extrato.CodOri = Convert.ToInt32(linha["Cod_Ori"]);
                extrato.Origem = Convert.ToString(linha["Ori_Rend"]);
                extrato.RendDesc = Convert.ToString(linha["Rend_Desc"]);
                extrato.ValPagtoR1 = Convert.ToString(linha["Valor_Pagto1"]);
                extrato.ValPagtoR2 = Convert.ToString(linha["Valor_Pagto2"]);
                extrato.ValPagtoR3 = Convert.ToString(linha["Valor_Pagto3"]);
                extrato.CodPagtoR1 = Convert.ToInt32(linha["Cod_Pagto1"]);
                extrato.CodPagtoR2 = Convert.ToInt32(linha["Cod_Pagto2"]);
                extrato.CodPagtoR3 = Convert.ToInt32(linha["Cod_Pagto3"]);
                extrato.NomePagtoR1 = Convert.ToString(linha["Pagto1"]);
                extrato.NomePagtoR2 = Convert.ToString(linha["Pagto2"]);
                extrato.NomePagtoR3 = Convert.ToString(linha["Pagto3"]);
                lista.Add(extrato);
            }
            return lista;
        }
    }
}

using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Linq;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Painel_Tipo_Desp_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Painel_Tipo_Desp_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosCarregaTipoDespMes(Painel_Tipo_Desp_C painelTipoDesp_Desp, CommandType commandType, string text)
        {
            DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);

            foreach (DataRow linha in dt.Rows)
            {
                Painel_Tipo_Desp painelTipoMeta = new Painel_Tipo_Desp();
                painelTipoMeta.TipoDesp = Convert.ToString(linha["Cod_Tipo_Desp"]);
                painelTipoMeta.TipoDespDesc = Convert.ToString(linha["Desc_Tipo_Desp"]);
                painelTipoMeta.PerTipoDesp = Convert.ToDouble(linha["Perc_Tipo_Desp"]);
                painelTipoMeta.AnoTipoDesp = Convert.ToString(linha["Ano_Venc"]);
                painelTipoMeta.CodMesTipoDesp = Convert.ToString(linha["Cod_Mes"]);
                painelTipoMeta.DescMesTipoDesp = Convert.ToString(linha["Mes_Pagto"]);
                painelTipoMeta.ConsumoMes = Convert.ToDouble(linha["Val_Total"]);
                painelTipoMeta.ValorTipoDesp = Convert.ToDouble(linha["Valor_Tipo_Desp"]);
                painelTipoMeta.ValorMeta = Convert.ToDouble(linha["Valor_Meta"]);
                decimal? vlrTipoDespNull = (linha["Perc_Tipo_Gasto"] == null || linha["Perc_Tipo_Gasto"] is DBNull) ? (decimal?)null
                               : (decimal?)linha["Perc_Tipo_Gasto"];
                if (vlrTipoDespNull != null)
                {
                    painelTipoMeta.PerTipoDespRel = Convert.ToDouble(linha["Perc_Tipo_Gasto"]);
                }
                else
                {
                    painelTipoMeta.PerTipoDespRel = 0;
                }



                painelTipoDesp_Desp.Add(painelTipoMeta);
            }
        }

        public Painel_Tipo_Desp_C CarregaTipoDespMes(Painel_Tipo_Desp painelTipoDesp)
        {
            Painel_Tipo_Desp_C painelTipoDesp_C = new Painel_Tipo_Desp_C();
            StringBuilder listar = new StringBuilder();
            try
            {
                listar.Append(" SELECT tp.Cod_Tipo_Desp, tp.Desc_Tipo_Desp, tp.Perc_Tipo_Desp, agrup.Ano_Venc, ");
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp))
                {

                    listar.Append("  mes.Cod_Mes, mes.DSC_MES Mes_Pagto,  ");
                }

                listar.Append(" agrup.valor_agrup Val_Total, SUM(COALESCE(pg.Val_Total, 0)) Valor_Tipo_Desp, ");
                listar.Append("  CAST(ROUND((SUM(NULLIF(pg.Val_Total, 0)) * 100.0) / NULLIF(agrup.valor_agrup, 0), 2) AS decimal(5, 2)) Perc_Tipo_Gasto, ");

                listar.Append(" (SELECT SUM(COALESCE(met3.valor_meta, 0)) FROM categoria_meta met3 ");
                listar.Append(" INNER JOIN categoria cat3 on cat3.cod_cat = met3.cod_cat ");
                listar.Append(" WHERE exists(SELECT 1 FROM despesa desp3 JOIN lancamento_despesa lanc3 ON desp3.cod_desp = lanc3.cod_desp ");
                listar.Append(" JOIN pagamento pg3 on lanc3.id_desp = pg3.id_desp LEFT JOIN forma_pagamento fg3 ON(pg3.Cod_Pagto1 = fg3.Cod_Pagto) ");
                listar.Append(" WHERE desp3.cod_cat = cat3.cod_cat ");
                listar.Append(" AND desp3.Cod_Tipo_Desp = tp.Cod_Tipo_Desp ");
                if (!String.IsNullOrEmpty(painelTipoDesp.AnoTipoDesp))
                {
                    listar.Append(" AND YEAR(pg3.Data_Venc) = " + painelTipoDesp.AnoTipoDesp);
                }
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp))
                {

                    listar.Append(" AND MONTH(pg3.Data_Venc) = " + painelTipoDesp.CodMesTipoDesp);
                }
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp))
                {
                    listar.Append(" AND MONTH(met3.data_ini_meta) = " + painelTipoDesp.CodMesTipoDesp);
                }
                if (!String.IsNullOrEmpty(painelTipoDesp.AnoTipoDesp))
                {
                    listar.Append(" AND YEAR(met3.data_ini_meta) = " + painelTipoDesp.AnoTipoDesp);
                }

                if (painelTipoDesp.TipoPagto == "0") // Pagamento por Cartão 
                {
                    listar.Append(" AND fg3.Tipo_Pagto = 1 ");
                }

                else if (painelTipoDesp.TipoPagto == "1") // Fatura Cartão
                {
                    listar.Append(" AND cat3.Fatura_Cartao = 1 ");
                }

                else if (painelTipoDesp.TipoPagto == "2") // Outros
                {
                    listar.Append(" AND fg3.Tipo_Pagto <> 1 ");
                    listar.Append(" AND cat3.Fatura_Cartao = 0 ");
                }

                else if (painelTipoDesp.TipoPagto == "3") // Outros + Cartão
                {
                    listar.Append(" AND cat3.Fatura_Cartao = 0 ");
                }

                else if (painelTipoDesp.TipoPagto == "4") // Outros + Fatura
                {
                    listar.Append(" AND (fg3.Tipo_Pagto = 0 OR cat3.Fatura_Cartao = 1) ");
                }

                listar.Append(" )) AS valor_meta ");

                listar.Append(" FROM tipo_despesa tp ");
                listar.Append(" JOIN (SELECT '1' COD_MES, 'Janeiro' AS DSC_MES UNION ");
                listar.Append(" SELECT '2' COD_MES, 'Fevereiro' AS DSC_MES UNION ");
                listar.Append(" SELECT '3' COD_MES, 'Março' AS DSC_MES UNION ");
                listar.Append(" SELECT '4' COD_MES, 'Abril' AS DSC_MES UNION ");
                listar.Append(" SELECT '5' COD_MES, 'Maio' AS DSC_MES UNION ");
                listar.Append(" SELECT '6' COD_MES, 'Junho' AS DSC_MES UNION ");
                listar.Append(" SELECT '7' COD_MES, 'Julho' AS DSC_MES UNION ");
                listar.Append(" SELECT '8' COD_MES, 'Agosto' AS DSC_MES UNION ");
                listar.Append(" SELECT '9' COD_MES, 'Setembro' AS DSC_MES UNION ");
                listar.Append(" SELECT '10' COD_MES, 'Outubro' AS DSC_MES UNION ");
                listar.Append(" SELECT '11' COD_MES, 'Novembro' AS DSC_MES UNION ");
                listar.Append(" SELECT '12' COD_MES, 'Dezembro' AS DSC_MES) mes ON (1 = 1) ");
                listar.Append(" LEFT JOIN despesa desp ON desp.Cod_Tipo_Desp = tp.Cod_Tipo_Desp ");
                listar.Append(" INNER JOIN lancamento_despesa ld ON desp.Cod_Desp = ld.Cod_Desp ");
                listar.Append(" LEFT JOIN (SELECT YEAR(pgto.Data_Venc) Ano_Venc, MONTH(pgto.Data_Venc) Mes_Venc, ");
                listar.Append(" SUM(COALESCE(pgto.Val_Total, 0)) valor_agrup FROM pagamento pgto ");
                listar.Append(" LEFT JOIN lancamento_despesa ld on ld.ID_Desp = pgto.Id_Desp ");
                listar.Append(" INNER JOIN despesa dps on ld.Cod_Desp =  dps.Cod_Desp ");
                listar.Append(" LEFT JOIN forma_pagamento fg ON(pgto.Cod_Pagto1 = fg.Cod_Pagto) ");
                listar.Append(" JOIN categoria cat ON cat.Cod_Cat = ld.Cod_Cat ");
                listar.Append(" WHERE 1 = 1 ");
                if (!string.IsNullOrWhiteSpace(painelTipoDesp.PagRel))
                {
                    listar.Append(" AND pgto.Pag_Rel = '" + painelTipoDesp.PagRel + " '");
                }
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp) && painelTipoDesp.CodMesTipoDesp != "0")
                {
                    listar.Append(" AND MONTH(pgto.Data_Venc) = " + painelTipoDesp.CodMesTipoDesp);
                }
                listar.Append(" AND YEAR(pgto.Data_Venc) = " + painelTipoDesp.AnoTipoDesp);

                if (painelTipoDesp.TipoPagto == "0") // Pagamento por Cartão 
                {
                    listar.Append(" AND fg.Tipo_Pagto = 1 ");
                }

                else if (painelTipoDesp.TipoPagto == "1") // Fatura Cartão
                {
                    listar.Append(" AND cat.Fatura_Cartao = 1 ");
                }

                else if (painelTipoDesp.TipoPagto == "2") // Outros
                {
                    listar.Append(" AND fg.Tipo_Pagto <> 1 ");
                    listar.Append(" AND cat.Fatura_Cartao = 0 ");
                }

                else if (painelTipoDesp.TipoPagto == "3") // Outros + Cartão
                {
                    listar.Append(" AND cat.Fatura_Cartao = 0 ");
                }

                else if (painelTipoDesp.TipoPagto == "4") // Outros + Fatura
                {
                    listar.Append(" AND (fg.Tipo_Pagto = 0 OR cat.Fatura_Cartao = 1) ");
                }
                listar.Append(" GROUP BY YEAR(pgto.Data_Venc), MONTH(pgto.Data_Venc)) agrup ON (agrup.Mes_Venc = mes.COD_MES) ");
                listar.Append(" LEFT JOIN pagamento pg ON ld.ID_Desp = pg.Id_Desp AND MONTH(pg.Data_Venc) = mes.cod_mes ");
                listar.Append(" LEFT JOIN forma_pagamento fg1 ON(pg.Cod_Pagto1 = fg1.Cod_Pagto) ");
                listar.Append(" JOIN categoria cat1 ON cat1.Cod_Cat = ld.Cod_Cat ");

                listar.Append(" WHERE YEAR(pg.Data_Venc) = " + painelTipoDesp.AnoTipoDesp );
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp) && painelTipoDesp.CodMesTipoDesp != "0")
                {
                    listar.Append(" AND MONTH(pg.Data_Venc) = " + painelTipoDesp.CodMesTipoDesp);
                }

                if (!string.IsNullOrWhiteSpace(painelTipoDesp.PagRel))
                {
                    listar.Append(" AND pg.Pag_Rel = '" + painelTipoDesp.PagRel + " '");
                }
                if (!string.IsNullOrWhiteSpace(painelTipoDesp.TipoDesp))
                {
                    listar.Append(" AND desp.Cod_Tipo_Desp = " + painelTipoDesp.TipoDesp);
                }

                if (painelTipoDesp.TipoPagto == "0") // Pagamento por Cartão 
                {
                    listar.Append(" AND fg1.Tipo_Pagto = 1 ");
                }

                else if (painelTipoDesp.TipoPagto == "1") // Fatura Cartão
                {
                    listar.Append(" AND cat1.Fatura_Cartao = 1 ");
                }

                else if (painelTipoDesp.TipoPagto == "2") // Outros
                {
                    listar.Append(" AND fg1.Tipo_Pagto <> 1 ");
                    listar.Append(" AND cat1.Fatura_Cartao = 0 ");
                }

                else if (painelTipoDesp.TipoPagto == "3") // Outros + Cartão
                {
                    listar.Append(" AND cat1.Fatura_Cartao = 0 ");
                }

                else if (painelTipoDesp.TipoPagto == "4") // Outros + Fatura
                {
                    listar.Append(" AND (fg1.Tipo_Pagto = 0 OR cat1.Fatura_Cartao = 1) ");
                }

                listar.Append(" GROUP BY tp.Cod_Tipo_Desp, tp.Desc_Tipo_Desp, tp.Perc_Tipo_Desp, agrup.Ano_Venc, ");
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp))
                {

                    listar.Append("  mes.COD_MES, mes.DSC_MES,  ");
                }
                listar.Append("  agrup.valor_agrup ");
                listar.Append(" ORDER BY ");
                if (!String.IsNullOrEmpty(painelTipoDesp.CodMesTipoDesp))
                {

                    listar.Append("   CAST(mes.Cod_Mes as int),  ");
                }
               listar.Append(" tp.Cod_Tipo_Desp; ");

                ParametrosCarregaTipoDespMes(painelTipoDesp_C, CommandType.Text, listar.ToString());
                return painelTipoDesp_C;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}

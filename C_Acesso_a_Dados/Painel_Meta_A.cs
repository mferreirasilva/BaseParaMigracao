using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Painel_Meta_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Painel_Meta_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }


        private void ParametrosConsultarPesquisar(Painel_Meta_C painelMeta_C, CommandType commandType, string text)
        {
            DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);

            foreach (DataRow linha in dt.Rows)
            {
                Painel_Meta painelMeta = new Painel_Meta();
                painelMeta.CodCat = Convert.ToInt32(linha["Cod_Cat"]);
                painelMeta.Categoria = Convert.ToString(linha["Cat_Desp"]);
                painelMeta.ConsumoMeta = Convert.ToDouble(linha["Val_Total"]);
                painelMeta.ValorMeta = Convert.ToDouble(linha["Valor_Meta"]);
                painelMeta.SaldoMeta = Convert.ToDouble(linha["Valor_Meta"]) - painelMeta.ConsumoMeta;
                painelMeta.MesVencto = Convert.ToString(linha["Data_Ini_Meta"]);
                painelMeta.FaturaCartao = Convert.ToBoolean(linha["Fatura_Cartao"]);
                painelMeta.StatusCat = Convert.ToString(linha["Ativo"]);
                if (painelMeta.StatusCat == "0")
                {
                    painelMeta.StatusCat = "Não";
                }
                else
                {
                    painelMeta.StatusCat = "Sim";
                }
                //painelMeta.TipoPagto = Convert.ToString(linha["Tipo_Pagto"]);

                //if (tipoPgto == "0" || painelMeta.FaturaCartao == true)
                //{
                //    painelMeta.TipoPagto = "4";
                //}

                //if (tipoPgto == "1") //Pagamento por Cartão
                //{
                //    painelMeta.TipoPagto = "0";
                //}

                //else if (tipoPgto == "0") // Outros pagamentos
                //{
                //    painelMeta.TipoPagto = "2";
                //}

                //else if (painelMeta.FaturaCartao == true) // Fatura Cartão
                //{
                //    painelMeta.TipoPagto = "1";
                //}




                painelMeta_C.Add(painelMeta);
            }

            #region código antigo
            //foreach (DataRow linha in dt.Rows)
            //{
            //    Painel_Meta painelMeta = new Painel_Meta();
            //    painelMeta.IdDesp = Convert.ToInt32(linha["Id_Desp"]);
            //    painelMeta.DataDesp = Convert.ToDateTime(linha["Data_Desp"]);
            //    painelMeta.CodDesp = Convert.ToInt32(linha["Cod_Desp"]);
            //    painelMeta.DescDesp = Convert.ToString(linha["Desc_Desp"]);
            //    painelMeta.DetDesp = Convert.ToString(linha["Det_Desp"]);
            //    painelMeta.CodCat = Convert.ToInt32(linha["Cod_Cat"]);
            //    painelMeta.CatDesp = Convert.ToString(linha["Cat_Desp"]);
            //    painelMeta.DetDesp = Convert.ToString(linha["Det_Desp"]);
            //    painelMeta.CodComp = Convert.ToInt32(linha["Cod_Comp"]);
            //    painelMeta.NomComp = Convert.ToString(linha["Nom_Comp"]);
            //    painelMeta.PagRel = Convert.ToString(linha["Pag_Rel"]);
            //    painelMeta.ValDesp = Convert.ToString(linha["Val_Desp"]);
            //    painelMeta.ValPagto1 = Convert.ToString(linha["Val_Pagto1"]);
            //    painelMeta.ValPagto2 = Convert.ToString(linha["Val_Pagto2"]);
            //    painelMeta.ValPagto3 = Convert.ToString(linha["Val_Pagto3"]);
            //    painelMeta.ValTotal = Convert.ToString(linha["Val_Total"]);
            //    painelMeta.SeqLancPagto = Convert.ToInt32(linha["Seq_Lanc_Pagto"]);
            //    painelMeta.CodPagto1 = Convert.ToInt32(linha["Cod_Pagto1"]);
            //    painelMeta.CodPagto2 = Convert.ToInt32(linha["Cod_Pagto2"]);
            //    painelMeta.CodPagto3 = Convert.ToInt32(linha["Cod_Pagto3"]);
            //    painelMeta.NomPagto1 = Convert.ToString(linha["Pagto1"]);
            //    painelMeta.NomPagto2 = Convert.ToString(linha["Pagto2"]);
            //    painelMeta.NomPagto3 = Convert.ToString(linha["Pagto3"]);
            //    painelMeta.DataPagto = Convert.ToDateTime(linha["Data_Pagto"]);
            //    painelMeta.DataVenc = Convert.ToDateTime(linha["Data_Venc"]);
            //    painelMeta.IdPagto = Convert.ToInt32(linha["Id_Pagto"]);
            //    painelMeta.IdMetaCat = Convert.ToInt32(linha["Id_Meta_Cat"] == DBNull.Value ? painelMeta.IdMetaCat : 0);
            //    painelMeta_C.Add(painelMeta);
            //}
            #endregion
        }

        public Painel_Meta_C CarregaDadosPainelMeta(Painel_Meta painelMeta)
        {
            Painel_Meta_C painelMeta_C = new Painel_Meta_C();
            StringBuilder listar = new StringBuilder();

            //var anofiltro = DateTime.Now.Year.ToString().Substring(4);

            try
            {
                listar.Clear();
                #region consuta antiga
                //if (painelMeta.CodCat > 0)
                //{
                //    listar.AppendFormat(" AND cat.Cod_Cat  = {0}", painelMeta.CodCat);
                //    listar.Append(" SELECT ld.ID_Desp, ld.Data_Desp, desp.Desc_Desp, cat.Cat_Desp, ld.Det_Desp, comp.Nom_Comp, pd.Pag_Rel, pd.Val_Desp,");
                //    listar.Append(" pd.Val_Pagto1, fp1.Nom_Pagto as Pagto1, pd.Val_Pagto2, fp2.Nom_Pagto as Pagto2, pd.Val_Pagto3,");
                //    listar.Append(" fp3.Nom_Pagto as Pagto3, pd.Val_Total, pd.Data_Venc, pd.Data_Pagto,");
                //    listar.Append(" ld.Cod_Cat, ld.Cod_Comp, pd.Cod_Pagto1, pd.Cod_Pagto2, pd.Cod_Pagto3,");
                //    listar.Append(" pd.Id_Pagto, ld.Cod_Desp, pd.Seq_Parc, ld.Seq_Lanc_Pagto, pd.Id_Meta_Cat FROM lancamento_despesa AS ld");
                //    listar.Append(" JOIN categoria AS cat ON ld.Cod_Cat = cat.Cod_Cat");
                //    listar.Append(" JOIN despesa AS desp ON ld.Cod_Desp = desp.Cod_Desp");
                //    listar.Append(" JOIN comprador AS comp ON ld.Cod_Comp = comp.Cod_Comp");
                //    listar.Append(" JOIN pagamento as pd ON ld.ID_Desp = pd.Id_Desp");
                //    listar.Append(" JOIN usuario as usAlt ON ld.Cod_User_Alt = usAlt.Cod_User");
                //    listar.Append(" LEFT JOIN forma_pagamento as fp1 ON pd.Cod_Pagto1 = fp1.Cod_Pagto");
                //    listar.Append(" LEFT JOIN forma_pagamento as fp2 ON pd.Cod_Pagto2 = fp2.Cod_Pagto");
                //    listar.Append(" LEFT JOIN forma_pagamento as fp3 ON pd.Cod_Pagto3 = fp3.Cod_Pagto");
                //    listar.Append(" LEFT JOIN usuario as uslanc ON ld.Cod_User_Lanc = uslanc.Cod_User");
                //    listar.Append(" LEFT JOIN categoria_meta as meta on pd.Id_Meta_Cat = meta.Id_Meta");
                //    listar.Append(" WHERE YEAR (ld.Data_Desp) = (SELECT DISTINCT (YEAR(Data_Desp)) FROM lancamento_despesa where YEAR (Data_Desp) = " + painelMeta.AnoDesp + ")");
                //}
                //else
                //{
                //    listar.Append(" select ld.Cod_Cat, cat.Cat_Desp,  sum(cast(replace(replace(pd.Val_Desp, '.', ''), ',', '.')");
                //    listar.Append(" as decimal(10, 2))) as Val_Desp, COALESCE(met.Valor_Meta, '0.00') as Valor_Meta");
                //    listar.Append(" from lancamento_despesa ld left join categoria cat on cat.Cod_Cat = ld.Cod_Cat");
                //    listar.Append(" left join pagamento pd on ld.ID_Desp = pd.Id_Desp");
                //    listar.Append(" left join categoria_meta met on pd.Id_Meta_Cat = met.Id_Meta");
                //    listar.Append(" where YEAR(Data_Desp) = " + painelMeta.AnoDesp);
                //}
                #endregion
                listar.Append(" SELECT cat.Cod_Cat,  cat.Cat_Desp,  SUM(COALESCE(pd.Val_Total, 0)) AS Val_Total,  ");
                listar.Append(" COALESCE(met.Valor_Meta, 0) AS Valor_Meta,  mes.dsc_mes AS Data_Ini_Meta, mes.COD_MES, ");
                listar.Append(" cat.Fatura_Cartao,  met.Cod_Empr, cat.Ativo, ");
                listar.Append(" COALESCE(Valor_Meta - Val_Total,0) AS Saldo_Meta ");
                listar.Append(" ");

                //if (painelMeta.TipoPagto != "5")
                //{
                //    listar.Append(" , pd.Tipo_Pagto ");
                //}

               listar.Append(" FROM categoria cat ");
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
                listar.Append(" LEFT JOIN (SELECT met2.cod_cat, MONTH(met2.data_ini_meta) AS mes_meta, YEAR(met2.data_ini_meta) AS year_meta, ");
                listar.Append(" SUM(COALESCE(met2.valor_meta,0)) AS valor_meta, met2.Cod_Empr  FROM categoria_meta met2 GROUP BY met2.cod_cat, ");
                listar.Append(" MONTH(met2.data_ini_meta), YEAR(met2.data_ini_meta),  met2.Cod_Empr) met ");
                listar.Append(" ON(met.mes_meta = mes.cod_mes AND year_meta = " + painelMeta.AnoDesp);
                listar.Append(" AND met.cod_cat = cat.cod_cat) LEFT JOIN(SELECT ld.cod_cat, pg.id_meta_cat, YEAR(Data_Venc) AS year_pagto, ");
                listar.Append(" MONTH(Data_Venc) AS mes_pagto, SUM(Val_Total) AS Val_Total ");

                if (!string.IsNullOrWhiteSpace(painelMeta.MesDesp))
                {
                    listar.Append(" , MONTH(ld.Data_Desp) mes_desp");
                }

                if (painelMeta.TipoPagto != "5")
                {
                    listar.Append(" , fg.Tipo_Pagto ");
                }

                listar.Append(" FROM pagamento pg JOIN lancamento_despesa ld ON(ld.id_desp = pg.id_desp) ");
                listar.Append(" JOIN forma_pagamento fg ON(pg.Cod_Pagto1 = fg.Cod_Pagto) ");
                listar.Append(" GROUP BY ld.Cod_Cat, pg.Id_Meta_Cat,YEAR(Data_Venc), MONTH(Data_Venc) ");

                if (!string.IsNullOrWhiteSpace(painelMeta.MesDesp))
                {
                    listar.Append(" , MONTH(Data_Desp) ");
                }

                if (painelMeta.TipoPagto != "5")
                {
                    listar.Append(" , fg.Tipo_Pagto ) pd ");
                }
                else
                {
                    listar.Append(" ) pd ");
                }


                listar.Append(" ON(mes.cod_mes = pd.Mes_Pagto ");
                listar.Append(" AND year_Pagto = " + painelMeta.AnoDesp + " AND pd.cod_cat = cat.cod_cat)");
                listar.Append(" WHERE 1 = 1 ");

                if (!string.IsNullOrWhiteSpace(painelMeta.MesDesp))
                {
                    listar.Append(" AND mes_desp = " + painelMeta.MesDesp);
                }

                if (painelMeta.StatusCat == "0") // Inativo 
                {
                    listar.Append(" AND cat.Ativo = 0 ");
                }
                else if (painelMeta.StatusCat == "1") // Ativo
                {
                    listar.Append(" AND cat.Ativo = 1 ");
                }

                if (painelMeta.TipoPagto == "0") // Pagamento por Cartão 
                {
                    listar.Append(" AND pd.Tipo_Pagto = 1 ");
                }

                else if (painelMeta.TipoPagto == "1") // Fatura Cartão
                {
                    listar.Append(" AND cat.Fatura_Cartao = 1 ");
                }

                else if (painelMeta.TipoPagto == "2") // Outros
                {
                    listar.Append(" AND pd.Tipo_Pagto <> 1 ");
                    listar.Append(" AND cat.Fatura_Cartao = 0 ");
                }

                else if (painelMeta.TipoPagto == "3") // Outros + Cartão
                {
                    listar.Append(" AND cat.Fatura_Cartao = 0 ");
                }

                else if (painelMeta.TipoPagto == "4") // Outros + Fatura
                {
                    listar.Append(" AND (pd.Tipo_Pagto = 0 OR cat.Fatura_Cartao = 1) ");
                }


                if (painelMeta.CodCat > 0)
                {
                    listar.Append(" AND cat.Cod_Cat = " + painelMeta.CodCat);
                }

                //if (painelMeta.FaturaCartao == false)
                //{
                //    listar.Append(" AND cat.Fatura_Cartao = 0 ");
                //}

                if (painelMeta.Situacaometa == "0")
                {
                    listar.Append(" AND COALESCE(Valor_Meta - Val_Total, 0) < 0 ");
                }

                else if (painelMeta.Situacaometa == "1")
                {
                    listar.Append(" AND COALESCE(Valor_Meta - Val_Total, 0) > 0 ");
                }

                else if (painelMeta.Situacaometa == "2")
                {
                    listar.Append(" AND COALESCE(Valor_Meta - Val_Total, 1) = 0 ");
                }

                else if (painelMeta.Situacaometa == "3")
                {
                    listar.Append(" AND (COALESCE(pd.Val_Total,0) = 0 AND COALESCE(met.Valor_Meta ,0)> 0) ");
                }

                else if (painelMeta.Situacaometa == "5")
                {
                    listar.Append(" AND (COALESCE(pd.Val_Total,0) > 0 ) ");
                }

                if (string.IsNullOrEmpty(painelMeta.MesVencto))
                {
                    listar.Append(" AND year_meta = " + painelMeta.AnoDesp);
                }
                else
                {
                    listar.Append(" AND ( met.mes_meta = " + painelMeta.MesVencto + " AND year_meta = " + painelMeta.AnoDesp + " )");
                }


                if (painelMeta.CodCat > 0)
                {
                    listar.Append(" AND cat.Cod_Cat = " + painelMeta.CodCat);
                }

                if (painelMeta.CodEmpr > 0)
                {
                    listar.Append(" AND met.Cod_Empr = " + painelMeta.CodEmpr);
                }

                listar.Append(" GROUP BY cat.Cod_Cat, cat.Cat_Desp, COALESCE(met.Valor_Meta, 0), mes.dsc_mes,mes.COD_MES,cat.Fatura_Cartao,  met.Cod_Empr, cat.Ativo, COALESCE(Valor_Meta - Val_Total,0) ");

                //Alter 22/04
                if (painelMeta.TipoPagto != "5")
                {
                    listar.Append(" , pd.Tipo_Pagto ");
                }

                listar.Append(" ORDER BY cat.Cod_Cat, CONVERT(numeric, mes.COD_MES)");

                ParametrosConsultarPesquisar(painelMeta_C, CommandType.Text, listar.ToString());
                return painelMeta_C;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public string BuscaValorMeta(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" select Valor_Meta from categoria_meta ");
                strSql.Append(" where Id_Meta = " + codigo);
                return cx.ExecutaDataReader(strSql.ToString(), "Valor_Meta");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                cx.Desconectar();
            }

        }
    }
}

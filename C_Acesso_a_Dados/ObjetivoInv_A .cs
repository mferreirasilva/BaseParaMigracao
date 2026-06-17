using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class ObjetivoInv_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public ObjetivoInv_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(ObjetivoInv objetivoInv)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodObjInv", objetivoInv.IdObjInv);
            conexao.AdicionarParametros("ObjDesc", objetivoInv.ObjDesc);
            conexao.AdicionarParametros("ObjVlr", objetivoInv.ObjVlr);
            conexao.AdicionarParametros("ObjVlrAtual", objetivoInv.ObjVlrAtual);
            conexao.AdicionarParametros("ObjDtLimite", objetivoInv.ObjDataLimite);
            conexao.AdicionarParametros("ObjDtAnalise", objetivoInv.ObjDataAnalise);
            conexao.AdicionarParametros("ObjAtivo", objetivoInv.Ativo);
            conexao.AdicionarParametros("CodEmpr", objetivoInv.CodEmpr);
            conexao.AdicionarParametros("CodUserLanc", objetivoInv.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", objetivoInv.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", objetivoInv.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", objetivoInv.DataAlt);
        }

        public void Inserir(ObjetivoInv objetivoInv)
        {
            strSql.Append(" INSERT INTO objetivo_investimento(Cod_Obj_Inv, Obj_Desc, Obj_Vlr, Obj_Vlr_Atual, Obj_Dt_Limite, Obj_Dt_Analise, Obj_Ativo, Cod_Empr, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodObjInv, @ObjDesc, @ObjVlr, @ObjVlrAtual, @ObjDtLimite, @ObjDtAnalise, @ObjAtivo, @CodEmpr, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(objetivoInv);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(ObjetivoInv objetivoInv)
        {
            strSql.Append(" UPDATE objetivo_investimento SET Obj_Desc = @ObjDesc, Obj_Vlr = @ObjVlr, Obj_Vlr_Atual = @ObjVlrAtual, Obj_Dt_Limite =  @ObjDtLimite, Obj_Dt_Analise = @ObjDtAnalise,  Obj_Ativo = @ObjAtivo, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Obj_Inv = " + objetivoInv.IdObjInv);
            ParametrosIncluirAlterar(objetivoInv);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM objetivo_investimento WHERE Cod_Obj_Inv =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Obj_Inv] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public ObjetivoInv_C Pesquisa(int? codigo, string nome, int ativo, int codEmpr)
        {
            // strSql.Append(" SELECT obj.*, empr.Abrev_Empr FROM objetivo_investimento obj left join empresa empr on obj.Cod_Empr = empr.Cod_Empr WHERE 1 = 1 ");       
            strSql.Append(" select  obj.*,  empr.Abrev_Empr, d.Vlr_Atual, d.Inv_Dt_Rend_Atu from objetivo_investimento obj ");
            strSql.Append(" left join empresa empr ON obj.Cod_Empr = empr.Cod_Empr ");
            strSql.Append(" left join ");
            strSql.Append(" (select c.Cod_Obj_Inv, sum(coalesce(c.Inv_Vlr_liq,0)) Vlr_Atual, MAX(CONVERT(DATETIME, c.Inv_Dt_Rend_Atu, 112)) Inv_Dt_Rend_Atu from lancamento_investimento inv ");
            strSql.Append(" join (select sum(b.Inv_Vlr_liq) Inv_Vlr_liq, inv2.Id_Lanc_Inv, obji.Cod_Obj_Inv ,MAX(CONVERT(DATETIME, b.Inv_Dt_Rend_Atu, 112)) Inv_Dt_Rend_Atu from ");
            strSql.Append(" (select Id_Lanc_Inv, max(CONVERT(DATETIME, Inv_Dt_Rend_Atu,112)) Inv_Dt_Rend_Atu from  movimento_investimento group by Id_Lanc_Inv ) a    ");
            strSql.Append(" join movimento_investimento b on a.Id_Lanc_Inv = b.Id_Lanc_Inv and a.Inv_Dt_Rend_Atu = b.Inv_Dt_Rend_Atu ");
            strSql.Append(" join lancamento_investimento inv2 on inv2.Id_Lanc_Inv = b.Id_Lanc_Inv ");
            strSql.Append(" join objetivo_investimento obji on inv2.Cod_Obj_Inv = obji.Cod_Obj_Inv ");

            if (ativo == 1)
            {
                string data = "''";
                strSql.Append(" where inv2.Inv_Dt_Res = " + data);
            }

            strSql.Append(" group by inv2.Id_Lanc_Inv, obji.Cod_Obj_Inv ) c ");
            strSql.Append(" on c.Id_Lanc_Inv = inv.Id_Lanc_Inv group by c.Cod_Obj_Inv) d on obj.Cod_Obj_Inv = d.Cod_Obj_Inv ");
            strSql.Append(" where 1 = 1 ");

            if (codigo > 0)
            {
                strSql.AppendFormat(" AND obj.Cod_Obj_Inv LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND obj.Obj_Desc LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND obj.Obj_Ativo = {0}", ativo);
            }
            if (codEmpr > 0)
            {
                strSql.AppendFormat(" AND obj.Cod_Empr = {0}", codEmpr);
            }
            strSql.Append(" ORDER BY obj.Obj_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var objetivoInv_C = new ObjetivoInv_C();
            foreach (DataRow linha in dt.Rows)
            {
                var objetivoInv = new ObjetivoInv();
                objetivoInv.IdObjInv = Convert.ToInt32(linha["Cod_Obj_Inv"]);
                objetivoInv.ObjDesc = Convert.ToString(linha["Obj_Desc"]);
                objetivoInv.ObjVlr = Convert.ToDecimal(linha["Obj_Vlr"]);
                objetivoInv.ObjDataLimite = Convert.ToDateTime(linha["Obj_Dt_Limite"]);
                objetivoInv.Ativo = Convert.ToBoolean(linha["Obj_Ativo"]);
                objetivoInv.CodEmpr = Convert.ToInt32(linha["Cod_Empr"]);
                objetivoInv.AbrevEmpr = Convert.ToString(linha["Abrev_Empr"]);
                objetivoInv.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                objetivoInv.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                objetivoInv.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                objetivoInv.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                decimal? vlrAtuNull = (linha["Vlr_Atual"] == null || linha["Vlr_Atual"] is DBNull) ? (decimal?)null
                   : (decimal?)linha["Vlr_Atual"];

                if (vlrAtuNull != null)
                {
                    objetivoInv.ObjVlrAtual = Convert.ToDecimal(linha["Vlr_Atual"]);
                }

                string dtAnaliseConv  = Convert.ToString(linha["Inv_Dt_Rend_Atu"]);
                if (!string.IsNullOrWhiteSpace(dtAnaliseConv))
                {
                    objetivoInv.ObjDataAnalise = dtAnaliseConv.Replace("00:00:00", "");
                }

              /*
              DateTime? dtAnaliseNull = (linha["Inv_Dt_Rend_Atu"] == null || linha["Inv_Dt_Rend_Atu"] is DBNull) ? (DateTime?)null
              : (DateTime?)linha["Obj_Dt_Analise"];

              if (dtAnaliseNull != null)
              {
                  objetivoInv.ObjDataAnalise = Convert.ToDateTime(linha["Inv_Dt_Rend_Atu"]);
              }
              else
              {
                  objetivoInv.ObjDataAnalise = null;
              }
              */


              objetivoInv_C.Add(objetivoInv);
            }
            return objetivoInv_C;
        }
    }
}

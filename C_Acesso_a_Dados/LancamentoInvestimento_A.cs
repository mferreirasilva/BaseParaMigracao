using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class LancamentoInvestimento_A
    {
        private const string V = "01-01-1900";
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();
        string operacao = "";

        public LancamentoInvestimento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        #region  ############ Lançamento  #############
        private void ParametrosIncluirAlterar(LancamentoInvestimento lancamentoInvestimento)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("IdLancInv", lancamentoInvestimento.IdLancInv);
            conexao.AdicionarParametros("InvDesc", lancamentoInvestimento.InvDesc);
            conexao.AdicionarParametros("InvData", lancamentoInvestimento.InvData);
            conexao.AdicionarParametros("InvVenc", lancamentoInvestimento.InvVenc);
            conexao.AdicionarParametros("InvRend", lancamentoInvestimento.InvRend);
            conexao.AdicionarParametros("InvIdx", lancamentoInvestimento.InvIdx);
            conexao.AdicionarParametros("InvTax", lancamentoInvestimento.InvTax);
            conexao.AdicionarParametros("InvRsc", lancamentoInvestimento.InvRsc);
            conexao.AdicionarParametros("InvVlrIni", lancamentoInvestimento.InvVlrIni);
            conexao.AdicionarParametros("InvDtRes", lancamentoInvestimento.InvDtRes);
            conexao.AdicionarParametros("InvMoeda", lancamentoInvestimento.InvMoeda);
            conexao.AdicionarParametros("CodPrdInv", lancamentoInvestimento.CodPrdInv);
            conexao.AdicionarParametros("CodTipo", lancamentoInvestimento.CodTipo);
            conexao.AdicionarParametros("CodCrt", lancamentoInvestimento.CodCrt);
            conexao.AdicionarParametros("CodObjInv", lancamentoInvestimento.CodObjInv);
            conexao.AdicionarParametros("CodUserAlt", lancamentoInvestimento.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", lancamentoInvestimento.DataAlt);
            if (operacao == "I")
            {
                conexao.AdicionarParametros("InvRec", lancamentoInvestimento.InvRecor);
                conexao.AdicionarParametros("InvQtdRec", lancamentoInvestimento.InvQtdRec);
                conexao.AdicionarParametros("InvNumRec", lancamentoInvestimento.InvNumRec);
                conexao.AdicionarParametros("InvSeqRec", lancamentoInvestimento.InvSeqRec);
                conexao.AdicionarParametros("InvGerDesp", lancamentoInvestimento.GerarDespesa);
                conexao.AdicionarParametros("IdDesp", lancamentoInvestimento.IdDesp);
                conexao.AdicionarParametros("CodUserLanc", lancamentoInvestimento.CodUserLanc);
                conexao.AdicionarParametros("DataLanc", lancamentoInvestimento.DataLanc);
            }
        }

        public void Inserir(LancamentoInvestimento lancamentoInvestimento)
        {
            operacao = "I";
            strSql.Append(" INSERT INTO lancamento_investimento(Id_Lanc_Inv, Inv_Desc, Inv_Data, Inv_Venc, Inv_Rend, Inv_Idx, Inv_Tax, Inv_Rsc, ");
            strSql.Append(" Inv_Vlr_Ini, Inv_Ger_Desp, Inv_Dt_Res, Id_Desp, Inv_Moeda, ");
            strSql.Append(" Cod_Prd_Inv, Cod_Tipo, Cod_Crt, Cod_Obj_Inv, Inv_Rec, Inv_Qtd_Rec, Inv_Num_Rec, Inv_Seq_Rec, ");
            strSql.Append(" Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @IdLancInv, @InvDesc, @InvData, @InvVenc, @InvRend, @InvIdx, @InvTax, @InvRsc, @InvVlrIni, ");
            strSql.Append(" @InvGerDesp, @InvDtRes, @IdDesp, @InvMoeda, @CodPrdInv, @CodTipo, ");
            strSql.Append(" @CodCrt, @CodObjInv, @InvRec, @InvQtdRec, @InvNumRec, @InvSeqRec, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(lancamentoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(LancamentoInvestimento lancamentoInvestimento)
        {
            operacao = "A";
            strSql.Append(" UPDATE lancamento_investimento SET Inv_Desc = @InvDesc, Inv_Data = @InvData, Inv_Venc = @InvVenc, Inv_Rend = @InvRend, ");
            strSql.Append(" Inv_Idx = @InvIdx, Inv_Tax = @InvTax, Inv_Rsc = @InvRsc, Inv_Vlr_Ini = @InvVlrIni, ");
            strSql.Append(" Inv_Dt_Res = @InvDtRes, Inv_Moeda = @InvMoeda, ");
            strSql.Append(" Cod_Prd_Inv = @CodPrdInv, Cod_Tipo = @CodTipo, Cod_Crt = @CodCrt, Cod_Obj_Inv = @CodObjInv,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt ");
            strSql.Append(" WHERE Id_Lanc_Inv = " + lancamentoInvestimento.IdLancInv);
            ParametrosIncluirAlterar(lancamentoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM lancamento_investimento WHERE Id_Lanc_Inv =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirTodasRecor(int codigo)
        {
            strSql.Append(" DELETE FROM lancamento_investimento WHERE Inv_Seq_Rec =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int ContRecor(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT Count (Inv_Seq_Rec) as Agrup FROM lancamento_investimento WHERE Inv_Seq_Rec =" + codigo);
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "Agrup"));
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

        public string RecorExclusao(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT Id_Lanc_Inv FROM lancamento_investimento WHERE Inv_Seq_Rec =" + codigo);
                return cx.ExecutaDataReader(strSql.ToString(), "Id_Lanc_Inv");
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

        public DataTable ObjetivoInv()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Obj_Inv, Obj_Desc FROM objetivo_investimento ORDER BY Obj_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable Corretora()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Crt, Crt_Desc FROM Corretora ORDER BY Crt_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable ProdutoInv()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Prd_Inv, Prd_Desc FROM produto_investimento ORDER BY Prd_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }


        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Lanc_Inv] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public int SequenceIDRecLancInv()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Rec_Lanc_Inv] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }
        #endregion

        #region ########### Movimemento  #############
        private void ParametrosIncluirAlterarMovto(LancamentoInvestimento lancamentoInvestimento)
        {
            conexao.LimparParametros();
            if (operacao == "I")
            {
                conexao.AdicionarParametros("CodUserLancMov", lancamentoInvestimento.CodUserLancMov);
                conexao.AdicionarParametros("DataLancMov", lancamentoInvestimento.DataLancMov);
                conexao.AdicionarParametros("IdLancInv", lancamentoInvestimento.IdLancInv);
                conexao.AdicionarParametros("MovtoValorIni", lancamentoInvestimento.LancMovtoIni);
            }
            conexao.AdicionarParametros("IdMovInv", lancamentoInvestimento.InvIdMovto);
            conexao.AdicionarParametros("InvDtRendAtu", lancamentoInvestimento.InvDtRendAtu);
            conexao.AdicionarParametros("InvVlrAtu", lancamentoInvestimento.InvVlrAtu);
            conexao.AdicionarParametros("InvVlrLiq", lancamentoInvestimento.InvVlrLiq);
            conexao.AdicionarParametros("InvRendBruAtu", lancamentoInvestimento.InvRendBruAtu);
            conexao.AdicionarParametros("InvRendLiqAtu", lancamentoInvestimento.InvRendLiqAtu);
            conexao.AdicionarParametros("CodUserAltMov", lancamentoInvestimento.CodUserAltMov);
            conexao.AdicionarParametros("DataAltMov", lancamentoInvestimento.DataAltMov);
        }
        public int SequenceIdMovto()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Mov_Inv] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }
        public void InserirMovto(LancamentoInvestimento lancamentoInvestimento)
        {
            operacao = "I";
            strSql.Append(" INSERT INTO movimento_investimento(Id_Mov_Inv, Id_Lanc_Inv, Inv_Dt_Rend_Atu, Inv_Vlr_Atu, Inv_Vlr_Liq, Inv_Rend_Bru_Atu, Inv_Rend_Liq_Atu,  ");
            strSql.Append(" Cod_User_Lanc_Mov, Data_Lanc_Mov, Cod_User_Alt_Mov, Data_Alt_Mov, Movto_Valor_Ini )");
            strSql.Append(" VALUES ( @IdMovInv, @IdLancInv, @InvDtRendAtu, @InvVlrAtu, @InvVlrLiq, @InvRendBruAtu, @InvRendLiqAtu, @CodUserLancMov, @DataLancMov, @CodUserAltMov, @DataAltMov, @MovtoValorIni)");
            ParametrosIncluirAlterarMovto(lancamentoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void AlterarMovto(LancamentoInvestimento lancamentoInvestimento)
        {
            operacao = "A";
            strSql.Append(" UPDATE movimento_investimento SET Inv_Dt_Rend_Atu = @InvDtRendAtu, Inv_Vlr_Atu = @InvVlrAtu, Inv_Rend_Bru_Atu = @InvRendBruAtu, Inv_Rend_Liq_Atu = @InvRendLiqAtu, ");
            strSql.Append(" Cod_User_Alt_Mov = @CodUserAltMov, Data_Alt_Mov = @DataAltMov, Inv_Vlr_Liq = @InvVlrLiq ");
            strSql.Append(" WHERE Id_Mov_Inv = " + lancamentoInvestimento.InvIdMovto);
            ParametrosIncluirAlterarMovto(lancamentoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirMovto(int codigo)
        {
            strSql.Append(" DELETE FROM movimento_investimento WHERE Id_Mov_Inv =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirTodosMovto(int codigo)
        {
            strSql.Append(" DELETE FROM movimento_investimento WHERE Id_Lanc_Inv =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public List<LancamentoInvestimento> UltimoMvto(int codigo)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            List<LancamentoInvestimento> lancamentoInvestimentos = new List<LancamentoInvestimento>();
            using (SqlConnection cx = new SqlConnection(DadosDaConexao.StringDaConexao))
            {
                cx.Open();

                string sql = string.Format("select Inv_Vlr_Atu, Inv_Vlr_Liq, Inv_Rend_Bru_Atu, Inv_Rend_Liq_Atu from movimento_investimento where Inv_Dt_Rend_Atu = (select max(Inv_Dt_Rend_Atu) from movimento_investimento where Id_Lanc_Inv = @ID ) AND Id_Lanc_Inv = @ID ");


                using (SqlCommand cmd = new SqlCommand(sql, cx))
                {
                    cmd.Parameters.Add(new SqlParameter("@ID", codigo));

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        lancamentoInvestimentos.Add(new LancamentoInvestimento
                        {
                            InvVlrAtu = reader.GetDecimal(0),
                            InvVlrLiq = reader.GetDecimal(1),
                            InvRendBruAtu = reader.GetDecimal(2),
                            InvRendLiqAtu = reader.GetDecimal(3)
                        });

                        return lancamentoInvestimentos;
                    }
                }
                cx.Close();
            }
            return lancamentoInvestimentos;
        }

        public int BuscaMovtoIni(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                string strSql = string.Format(" select Id_Mov_Inv from movimento_investimento where Movto_Valor_Ini = 1 and Id_Lanc_Inv = " + codigo);
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "Id_Mov_Inv"));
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
        public LancamentoInvestimento_C PesquisaMovto(int codigo)
        {
            var data = "01-01-1900";
            DateTime dtresgate = Convert.ToDateTime(data);
            string dtresgateUS = dtresgate.ToString("yyyy-MM-dd");

            strSql.Append("select * from movimento_investimento");
            strSql.Append(" WHERE Id_Lanc_Inv = " + codigo);
            strSql.Append(" ORDER BY Inv_Dt_Rend_Atu desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var lancamentoInvestimento_C = new LancamentoInvestimento_C();
            foreach (DataRow linha in dt.Rows)
            {
                var lancamentoInvestimento = new LancamentoInvestimento();
                lancamentoInvestimento.IdLancInv = Convert.ToInt32(linha["Id_Lanc_Inv"]);
                lancamentoInvestimento.InvIdMovto = Convert.ToInt32(linha["Id_Mov_Inv"]);

                decimal? vlrAtuNull = (linha["Inv_Vlr_Atu"] == null || linha["Inv_Vlr_Atu"] is DBNull) ? (decimal?)null
                : (decimal?)linha["Inv_Vlr_Atu"];

                if (vlrAtuNull != null)
                {
                    lancamentoInvestimento.InvVlrAtu = Convert.ToDecimal(linha["Inv_Vlr_Atu"]);

                }

                decimal? vlrRendBruAtuNull = (linha["Inv_Rend_Bru_Atu"] == null || linha["Inv_Rend_Bru_Atu"] is DBNull) ? (decimal?)null
                : (decimal?)linha["Inv_Rend_Bru_Atu"];

                if (vlrRendBruAtuNull != null)
                {
                    lancamentoInvestimento.InvRendBruAtu = Convert.ToDecimal(linha["Inv_Rend_Bru_Atu"]);

                }

                decimal? vlrRendLiqAtuNull = (linha["Inv_Rend_Liq_Atu"] == null || linha["Inv_Rend_Liq_Atu"] is DBNull) ? (decimal?)null
                : (decimal?)linha["Inv_Vlr_Atu"];

                if (vlrRendLiqAtuNull != null)
                {
                    lancamentoInvestimento.InvRendLiqAtu = Convert.ToDecimal(linha["Inv_Rend_Liq_Atu"]);

                }

                DateTime? dtRendAtuNull = (linha["Inv_Dt_Rend_Atu"] == null || linha["Inv_Dt_Rend_Atu"] is DBNull) ? (DateTime?)null
                : (DateTime?)linha["Inv_Dt_Rend_Atu"];

                if (dtRendAtuNull != null)
                {
                    lancamentoInvestimento.InvDtRendAtu = Convert.ToDateTime(linha["Inv_Dt_Rend_Atu"]);
                }
                else
                {
                    lancamentoInvestimento.InvDtRendAtu = null;
                }

                lancamentoInvestimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                //lancamentoInvestimento.UserLanc = Convert.ToString(linha["Login"]);
                lancamentoInvestimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                lancamentoInvestimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                //lancamentoInvestimento.UserAlt = Convert.ToString(linha["Login"]);
                lancamentoInvestimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                lancamentoInvestimento_C.Add(lancamentoInvestimento);
            }
            return lancamentoInvestimento_C;
        }
        #endregion

        #region ############## Aporte ################
        private void ParametrosIncluirAlterarAporte(LancamentoInvestimento lancamentoInvestimento)
        {
            conexao.LimparParametros();
            if (operacao == "I")
            {
                conexao.AdicionarParametros("CodUserLancApt", lancamentoInvestimento.CodUserLancApt);
                conexao.AdicionarParametros("DataLancApt", lancamentoInvestimento.DtLancApt);
                conexao.AdicionarParametros("IdLancInv", lancamentoInvestimento.IdLancInv);
            }
            conexao.AdicionarParametros("AptValorIni", lancamentoInvestimento.LancAporteIni);
            conexao.AdicionarParametros("IdApt", lancamentoInvestimento.IdAporte);
            conexao.AdicionarParametros("AptData", lancamentoInvestimento.DataAporte);
            conexao.AdicionarParametros("AptValor", lancamentoInvestimento.ValorAporte);
            conexao.AdicionarParametros("CodUserAltApt", lancamentoInvestimento.CodUserAltApt);
            conexao.AdicionarParametros("DataAltApt", lancamentoInvestimento.DtAltApt);
        }

        public int SequenceIdAporte()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Apt] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public void InserirAporte(LancamentoInvestimento lancamentoInvestimento)
        {
            operacao = "I";
            strSql.Append(" INSERT INTO aporte_investimento(Id_Apt, Id_Lanc_Inv, APT_DATE, APT_VALOR, APT_VALOR_INI, ");
            strSql.Append(" Cod_User_Lanc_Apt, Data_Lanc_Apt, Cod_User_Alt_Apt, Data_Alt_Apt )");
            strSql.Append(" VALUES ( @IdApt, @IdLancInv, @AptData, @AptValor, @AptValorIni, @CodUserLancApt, @DataLancApt, @CodUserAltApt, @DataAltApt)");
            ParametrosIncluirAlterarAporte(lancamentoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void AlterarAporte(LancamentoInvestimento lancamentoInvestimento)
        {
            operacao = "A";
            strSql.Append(" UPDATE aporte_investimento SET APT_DATE = @AptData, APT_VALOR = @AptValor, ");
            strSql.Append(" Cod_User_Alt_Apt = @CodUserAltApt, DATA_ALT_APT = @DataAltApt ");
            strSql.Append(" WHERE Id_Apt = " + lancamentoInvestimento.IdAporte);
            ParametrosIncluirAlterarAporte(lancamentoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirAporte(int codigo)
        {
            strSql.Append(" DELETE FROM aporte_investimento WHERE Id_Apt = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }
        public void ExcluirTodosAporte(int codigo)
        {
            strSql.Append(" DELETE FROM aporte_investimento WHERE Id_Lanc_Inv = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int BuscaAporteIni(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                string strSql = string.Format(" select Id_Apt from aporte_investimento where APT_VALOR_INI = 1 and Id_Lanc_Inv = " + codigo);
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "Id_Apt"));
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
        #endregion

        #region ########### Consulta Geral ###########
        public LancamentoInvestimento_C Pesquisa(int? codigo, string nome, int ativo, int tipoPesquisa)
        {
            /*tipoPesquisa
             0 = Lançamento Investimento
             1 = Movimentos Investimento
             2 = Aporte Investimento
            */
            var data = "01-01-1900";
            DateTime dtresgate = Convert.ToDateTime(data);
            string dtresgateUS = dtresgate.ToString("yyyy-MM-dd");

            strSql.Clear();

          strSql.Append(" SELECT inv.Id_Lanc_Inv, inv.Inv_Data, inv.Cod_Obj_Inv, obj.Obj_Desc, inv.Cod_Crt, crt.Crt_Desc, inv.Inv_Rec, ");

            if (tipoPesquisa == 0)
            {
                strSql.Append(" coalesce(ap.Valor_Apt, 0) Valor_Apt, ");
                strSql.Append(" coalesce(mov2.Inv_Vlr_liq, 0) Inv_Vlr_liq, ");
                strSql.Append(" coalesce(mov2.Inv_Vlr_Atu, 0) Inv_Vlr_Atu, ");
                strSql.Append(" coalesce(mov2.Inv_Rend_Liq_Atu, 0) Inv_Rend_Liq_Atu, ");
                strSql.Append(" coalesce(mov2.Inv_Rend_Bru_Atu, 0) Inv_Rend_Bru_Atu, ");
                strSql.Append(" mov2.Inv_Dt_Rend_Atu, coalesce(desp.Cod_Comp, 0) Cod_Comp, comp.Nom_Comp, coalesce(desp.Cod_Desp, 0) Cod_Desp, cDesp.Desc_Desp, coalesce(pgto.Cod_Pagto1, 0 ) Cod_Pagto1, fpgto.Nom_Pagto, ");
            }
           if (tipoPesquisa == 1)
            {
                strSql.Append(" mov.Inv_Dt_Rend_Atu, coalesce(mov.Id_Mov_Inv,0) as Id_Mov_Inv, mov.Inv_Vlr_Atu, mov.Inv_Vlr_Liq, mov.Inv_Rend_Bru_Atu, mov.Inv_Rend_Liq_Atu,");
                strSql.Append(" mov.Cod_User_Lanc_Mov, userLancMov.Login, mov.Cod_User_Alt_Mov, userAlterMov.Login, mov.Data_Lanc_Mov, mov.Data_Alt_Mov, mov.Movto_Valor_Ini, ");
            }

            if (tipoPesquisa == 2)
            {
                strSql.Append(" apt.id_apt, apt.apt_date, apt.apt_valor, apt.apt_valor_ini, ");
                strSql.Append(" apt.Cod_User_Lanc_Apt, userLancApt.Login, apt.Cod_User_Alt_Apt, userAlterApt.Login, apt.Data_Lanc_Apt, apt.Data_Alt_Apt,");
            }

            strSql.Append(" inv.Cod_Prd_Inv, prd.Prd_Desc, inv.Cod_Tipo, tip.Tip_Desc, tip.Tip_Cat, inv.Inv_Desc, inv.Inv_Ger_Desp, inv.Inv_Moeda, ");
            strSql.Append(" inv.Inv_Rsc, inv.Inv_Idx, inv.Inv_Rend, inv.Inv_Tax, inv.Inv_Vlr_Ini,  ");
            strSql.Append(" inv.Inv_Venc, inv.Inv_Dt_Res, inv.Id_Desp, inv.Inv_Qtd_Rec, inv.Inv_Num_Rec, inv.Inv_Seq_Rec, ");
            strSql.Append(" inv.Cod_User_Lanc, userLanc.Login, inv.Cod_User_Alt, userAlter.Login, inv.Data_Lanc, Inv.Data_Alt FROM lancamento_investimento inv ");
           
            if (tipoPesquisa == 1)
           {
                strSql.Append(" LEFT JOIN movimento_investimento mov ON inv.Id_Lanc_Inv = mov.Id_Lanc_Inv");
                strSql.Append(" LEFT JOIN usuario userLancMov ON mov.Cod_User_Lanc_Mov = userLancMov.Cod_User ");
                strSql.Append(" LEFT JOIN usuario userAlterMov ON mov.Cod_User_Lanc_Mov = userAlterMov.Cod_User ");
            }

            if (tipoPesquisa == 2)
            {
                strSql.Append(" LEFT JOIN aporte_investimento apt ON inv.Id_Lanc_Inv = apt.Id_Lanc_Inv");
                strSql.Append(" LEFT JOIN usuario userLancApt ON apt.Cod_User_Lanc_Apt = userLancApt.Cod_User ");
                strSql.Append(" LEFT JOIN usuario userAlterApt ON apt.Cod_User_Lanc_Apt = userAlterApt.Cod_User ");
            }
            strSql.Append(" LEFT JOIN corretora crt ON inv.Cod_Crt = crt.Cod_Crt ");
            strSql.Append(" LEFT JOIN objetivo_investimento obj ON inv.Cod_Obj_Inv = obj.Cod_Obj_Inv ");
            strSql.Append(" LEFT JOIN produto_investimento prd ON inv.Cod_Prd_Inv = prd.Cod_Prd_Inv ");
            strSql.Append(" LEFT JOIN tipo_investimento tip ON inv.Cod_Tipo = tip.Cod_Tipo ");
            strSql.Append(" LEFT JOIN lancamento_despesa desp ON inv.Id_Desp = desp.ID_Desp ");
            strSql.Append(" LEFT JOIN usuario userLanc ON inv.Cod_User_Lanc = userLanc.Cod_User ");
            strSql.Append(" LEFT JOIN usuario userAlter ON inv.Cod_User_Lanc = userAlter.Cod_User ");

            if (tipoPesquisa == 0)
            {
                strSql.Append(" LEFT JOIN (select Id_Lanc_Inv, coalesce(sum(Apt_Valor),0) Valor_Apt from aporte_investimento group by Id_Lanc_Inv) ap ON inv.Id_Lanc_Inv = ap.Id_Lanc_Inv ");
                strSql.Append(" LEFT JOIN(SELECT b.Id_Lanc_Inv, b.Inv_Dt_Rend_Atu, b.Inv_Vlr_liq, b.Inv_Vlr_Atu, b.Inv_Rend_Liq_Atu, b.Inv_Rend_Bru_Atu ");
                strSql.Append(" FROM (SELECT Id_Lanc_Inv, MAX(CONVERT(datetime, Inv_Dt_Rend_Atu, 112)) Inv_Dt_Rend_Atu FROM movimento_investimento ");
                strSql.Append(" GROUP BY Id_Lanc_Inv) a ");
                strSql.Append(" JOIN movimento_investimento b ON a.Id_Lanc_Inv = b.Id_Lanc_Inv AND a.Inv_Dt_Rend_Atu = b.Inv_Dt_Rend_Atu) mov2 ");
                strSql.Append(" ON inv.Id_Lanc_Inv = mov2.Id_Lanc_Inv ");
                strSql.Append(" LEFT JOIN comprador comp ON desp.Cod_Comp = comp.Cod_Comp ");
                strSql.Append(" LEFT JOIN despesa cDesp  ON desp.Cod_Desp = cDesp.Cod_Desp");
                strSql.Append(" LEFT JOIN pagamento pgto ON desp.ID_Desp = pgto.Id_Desp ");
                strSql.Append(" LEFT JOIN forma_pagamento fpgto ON pgto.Cod_Pagto1 = fpgto.Cod_Pagto ");
            }   
            strSql.Append(" WHERE 1 = 1 ");

            //if (tipoPesquisa == 0)
            //{

            //    strSql.Append(" AND mov.Inv_Dt_Rend_Atu = (select max(Inv_Dt_Rend_Atu) from movimento_investimento inv2 where inv2.Id_Lanc_Inv = inv.Id_Lanc_Inv AND inv2.Id_Lanc_Inv = inv.Id_Lanc_Inv ) ");
            //}

            //if (tipoPesquisa == 2)
            //{

            //}

            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND inv.Inv_Desc LIKE '%{0}%'", nome);
            }

            if (ativo == 0)
            {
                //strSql.AppendFormat(" AND inv.Inv_Dt_Res = " + "'" + dtresgateUS + "'");
                strSql.AppendFormat(" AND inv.Inv_Dt_Res = '' ");
            }

            if (codigo > 0)
            {
                if (tipoPesquisa == 0)
                {
                    strSql.AppendFormat(" AND inv.Id_Lanc_Inv LIKE '%{0}%'", codigo);
                    strSql.Append(" ORDER BY inv.Inv_Data desc");
                }
                else if (tipoPesquisa == 1)
                {
                    strSql.AppendFormat(" AND inv.Id_Lanc_Inv = " + codigo);
                    strSql.AppendFormat(" AND mov.Id_Mov_Inv > 0 ");
                    strSql.Append(" ORDER BY mov.Inv_Dt_Rend_Atu desc");
                }
                else if (tipoPesquisa == 2)
                {
                    strSql.AppendFormat(" AND inv.Id_Lanc_Inv = " + codigo);
                    strSql.AppendFormat(" AND apt.Id_Apt > 0 ");
                    strSql.Append(" ORDER BY apt.Apt_Date desc");
                }
            }
            else
            {
                strSql.Append(" ORDER BY inv.Inv_Data desc ");
            }

            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var lancamentoInvestimento_C = new LancamentoInvestimento_C();
            foreach (DataRow linha in dt.Rows)
            {
                var lancamentoInvestimento = new LancamentoInvestimento();
                lancamentoInvestimento.IdLancInv = Convert.ToInt32(linha["Id_Lanc_Inv"]);
                lancamentoInvestimento.InvData = Convert.ToDateTime(linha["Inv_Data"]);
                lancamentoInvestimento.InvDesc = Convert.ToString(linha["Inv_Desc"]);
                lancamentoInvestimento.InvVenc = Convert.ToDateTime(linha["Inv_Venc"]);
                lancamentoInvestimento.InvRend = Convert.ToDecimal(linha["Inv_Rend"]);
                lancamentoInvestimento.InvIdx = Convert.ToString(linha["Inv_Idx"]);
                lancamentoInvestimento.InvTax = Convert.ToDecimal(linha["Inv_Tax"]);
                lancamentoInvestimento.InvRsc = Convert.ToString(linha["Inv_Rsc"]);
                lancamentoInvestimento.InvVlrIni = Convert.ToDecimal(linha["Inv_Vlr_Ini"]);
                lancamentoInvestimento.GerarDespesa = Convert.ToBoolean(linha["Inv_Ger_Desp"]);
                lancamentoInvestimento.InvRecor = Convert.ToBoolean(linha["Inv_Rec"]);
                lancamentoInvestimento.InvMoeda = Convert.ToInt32(linha["Inv_Moeda"]);
                if (lancamentoInvestimento.InvMoeda == 0)
                {
                    lancamentoInvestimento.Moeda = "Real";
                }
                else
                {
                    lancamentoInvestimento.Moeda = "Dólar";
                }
                lancamentoInvestimento.CodPrdInv = Convert.ToInt32(linha["Cod_Prd_Inv"]);
                lancamentoInvestimento.PrdDesc = Convert.ToString(linha["Prd_Desc"]);
                lancamentoInvestimento.CodTipo = Convert.ToInt32(linha["Cod_Tipo"]);
                lancamentoInvestimento.TipDesc = Convert.ToString(linha["Tip_Desc"]);
                lancamentoInvestimento.TipCat = Convert.ToString(linha["Tip_Cat"]);
                lancamentoInvestimento.CodCrt = Convert.ToInt32(linha["Cod_Crt"]);
                lancamentoInvestimento.CrtDesc = Convert.ToString(linha["Crt_Desc"]);
                lancamentoInvestimento.CodObjInv = Convert.ToInt32(linha["Cod_Obj_Inv"]);
                lancamentoInvestimento.ObjDesc = Convert.ToString(linha["Obj_Desc"]);
                lancamentoInvestimento.InvDtRes = Convert.ToString(linha["Inv_Dt_Res"]);

                if (tipoPesquisa == 0)
                {
                    lancamentoInvestimento.AporteTotal = Convert.ToDecimal(linha["Valor_Apt"]);
                    lancamentoInvestimento.InvVlrLiq = Convert.ToDecimal(linha["Inv_Vlr_liq"]);
                    lancamentoInvestimento.InvVlrAtu = Convert.ToDecimal(linha["Inv_Vlr_Atu"]);
                    lancamentoInvestimento.InvRendLiqAtu = Convert.ToDecimal(linha["Inv_Rend_Liq_Atu"]);
                    lancamentoInvestimento.InvRendBruAtu = Convert.ToDecimal(linha["Inv_Rend_Bru_Atu"]);
                    DateTime? dtRendAtuNull = (linha["Inv_Dt_Rend_Atu"] == null || linha["Inv_Dt_Rend_Atu"] is DBNull) ? (DateTime?)null
                    : (DateTime?)linha["Inv_Dt_Rend_Atu"];

                    if (dtRendAtuNull != null)
                    {
                        lancamentoInvestimento.InvDtRendAtu = Convert.ToDateTime(linha["Inv_Dt_Rend_Atu"]);
                    }
                    else
                    {
                        lancamentoInvestimento.InvDtRendAtu = null;
                    }
                    lancamentoInvestimento.CodComp = Convert.ToInt32(linha["Cod_Comp"]);
                    lancamentoInvestimento.DescComp = Convert.ToString(linha["Nom_Comp"]);
                    lancamentoInvestimento.CodDesp = Convert.ToInt32(linha["Cod_Desp"]);
                    lancamentoInvestimento.DescDesp = Convert.ToString(linha["Desc_Desp"]);
                    lancamentoInvestimento.CodTipoPagto = Convert.ToInt32(linha["Cod_Pagto1"]);
                    lancamentoInvestimento.DescTipoPagto = Convert.ToString(linha["Nom_Pagto"]);

                }

                if (tipoPesquisa == 1)
                {
                    DateTime? dtRendAtuNull = (linha["Inv_Dt_Rend_Atu"] == null || linha["Inv_Dt_Rend_Atu"] is DBNull) ? (DateTime?)null
                    : (DateTime?)linha["Inv_Dt_Rend_Atu"];

                    if (dtRendAtuNull != null)
                    {
                        lancamentoInvestimento.InvDtRendAtu = Convert.ToDateTime(linha["Inv_Dt_Rend_Atu"]);
                    }
                    else
                    {
                        lancamentoInvestimento.InvDtRendAtu = null;
                    }

                    decimal? vlrAtuNull = (linha["Inv_Vlr_Atu"] == null || linha["Inv_Vlr_Atu"] is DBNull) ? (decimal?)null
                    : (decimal?)linha["Inv_Vlr_Atu"];

                    if (vlrAtuNull != null)
                    {
                        lancamentoInvestimento.InvVlrAtu = Convert.ToDecimal(linha["Inv_Vlr_Atu"]);
                    }
                    
                    decimal? vlrLiqNull = (linha["Inv_Vlr_Liq"] == null || linha["Inv_Vlr_Liq"] is DBNull) ? (decimal?)null
                    : (decimal?)linha["Inv_Vlr_Liq"];

                    if (vlrLiqNull != null)
                    {
                        lancamentoInvestimento.InvVlrLiq = Convert.ToDecimal(linha["Inv_Vlr_Liq"]);
                    }

                    decimal? vlrRendBruAtuNull = (linha["Inv_Rend_Bru_Atu"] == null || linha["Inv_Rend_Bru_Atu"] is DBNull) ? (decimal?)null
                    : (decimal?)linha["Inv_Rend_Bru_Atu"];

                    if (vlrRendBruAtuNull != null)
                    {
                        lancamentoInvestimento.InvRendBruAtu = Convert.ToDecimal(linha["Inv_Rend_Bru_Atu"]);
                    }

                    decimal? vlrRendLiqAtuNull = (linha["Inv_Rend_Liq_Atu"] == null || linha["Inv_Rend_Liq_Atu"] is DBNull) ? (decimal?)null
                    : (decimal?)linha["Inv_Rend_Liq_Atu"];

                    if (vlrRendLiqAtuNull != null)
                    {
                        lancamentoInvestimento.InvRendLiqAtu = Convert.ToDecimal(linha["Inv_Rend_Liq_Atu"]);
                    } 

                    lancamentoInvestimento.InvIdMovto = Convert.ToInt32(linha["Id_Mov_Inv"]);
                    lancamentoInvestimento.LancMovtoIni = Convert.ToBoolean(linha["Movto_Valor_Ini"]);
                    lancamentoInvestimento.CodUserLancMov = Convert.ToInt32(linha["Cod_User_Lanc_Mov"]);
                    lancamentoInvestimento.UserLancMov = Convert.ToString(linha["Login"]);
                    lancamentoInvestimento.DataLancMov = Convert.ToDateTime(linha["Data_Lanc_Mov"]);
                    lancamentoInvestimento.CodUserAltMov = Convert.ToInt32(linha["Cod_User_Alt_Mov"]);
                    lancamentoInvestimento.UserAltMov = Convert.ToString(linha["Login"]);
                    lancamentoInvestimento.DataAltMov = Convert.ToDateTime(linha["Data_Alt_Mov"]);
                }

                if (tipoPesquisa == 2)
                {
                    decimal? vlrAporte = (linha["APT_VALOR"] == null || linha["APT_VALOR"] is DBNull) ? (decimal?)null
                    : (decimal?)linha["APT_VALOR"];

                    if (vlrAporte != null)
                    {
                        lancamentoInvestimento.ValorAporte = Convert.ToDecimal(linha["APT_VALOR"]);
                    }

                    lancamentoInvestimento.IdAporte = Convert.ToInt32(linha["Id_Apt"]);
                    lancamentoInvestimento.LancAporteIni = Convert.ToBoolean(linha["Apt_Valor_Ini"]);
                    lancamentoInvestimento.DataAporte = Convert.ToDateTime(linha["APT_DATE"]);
                    lancamentoInvestimento.CodUserLancApt = Convert.ToInt32(linha["Cod_User_Lanc_Apt"]);
                    lancamentoInvestimento.UserLancApt = Convert.ToString(linha["Login"]);
                    lancamentoInvestimento.DtLancApt = Convert.ToDateTime(linha["Data_Lanc_Apt"]);
                    lancamentoInvestimento.CodUserAltApt = Convert.ToInt32(linha["Cod_User_Alt_Apt"]);
                    lancamentoInvestimento.UserAltApt = Convert.ToString(linha["Login"]);
                    lancamentoInvestimento.DtAltApt = Convert.ToDateTime(linha["Data_Alt_Apt"]);

                }

                lancamentoInvestimento.InvQtdRec = Convert.ToInt32(linha["Inv_Qtd_Rec"]);
                lancamentoInvestimento.InvNumRec = Convert.ToInt32(linha["Inv_Num_Rec"]);
                lancamentoInvestimento.InvSeqRec = Convert.ToInt32(linha["Inv_Seq_Rec"]);
                lancamentoInvestimento.IdDesp = Convert.ToInt32(linha["Id_Desp"]);
                lancamentoInvestimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                lancamentoInvestimento.UserLanc = Convert.ToString(linha["Login"]);
                lancamentoInvestimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                lancamentoInvestimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                lancamentoInvestimento.UserAlt = Convert.ToString(linha["Login"]);
                lancamentoInvestimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                lancamentoInvestimento_C.Add(lancamentoInvestimento);
            }
            return lancamentoInvestimento_C;
        }
        #endregion
    }
}

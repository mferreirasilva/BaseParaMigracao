using System;
using System.Data;
using C_Objeto_Transferencia;
using C_Modelo;
using System.Text;
using System.Globalization;
using System.Threading;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace C_Acesso_a_Dados
{
    public class PagamentoDespesa_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();


        public PagamentoDespesa_A(ConexaoDados cx)
        {
            this.conexao = cx;

            // Change current culture
            CultureInfo culture;
            if (Thread.CurrentThread.CurrentCulture.Name == "en-US")
                culture = CultureInfo.CreateSpecificCulture("pt-Br");
            else
                culture = CultureInfo.CreateSpecificCulture("pt-Br");

            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        public void ParametrosInserirAlterar(LancamentoDespesa lancamentoDespesa)
        {
            conexao.AdicionarParametrosValue("@IdPagto", lancamentoDespesa.IdPagto);
            conexao.AdicionarParametrosValue("@IdDesp", lancamentoDespesa.IdDespPagto);
            conexao.AdicionarParametrosValue("@DataVenc", lancamentoDespesa.DataVenc);
            conexao.AdicionarParametrosValue("@PagParc", lancamentoDespesa.PagParc);
            conexao.AdicionarParametrosValue("@QtdParc", lancamentoDespesa.QtdParc);
            conexao.AdicionarParametrosValue("@NumParc", lancamentoDespesa.NumParc);
            conexao.AdicionarParametrosValue("@SeqLancPagto", lancamentoDespesa.SeqLancPagto);
            conexao.AdicionarParametrosValue("@PagRel", lancamentoDespesa.PagRel);
            conexao.AdicionarParametrosValue("@CodPagto1", lancamentoDespesa.CodPagto1);
            conexao.AdicionarParametrosValue("@CodPagto2", lancamentoDespesa.CodPagto2);
            conexao.AdicionarParametrosValue("@CodPagto3", lancamentoDespesa.CodPagto3);
            conexao.AdicionarParametrosValue("@ValDesp", lancamentoDespesa.ValDesp);
            conexao.AdicionarParametrosValue("@ValDesc", lancamentoDespesa.ValDesc);
            conexao.AdicionarParametrosValue("@ValJuros", lancamentoDespesa.ValJuros);
            conexao.AdicionarParametrosValue("@ValTotal", lancamentoDespesa.ValTotal);
            conexao.AdicionarParametrosValue("@ValPagto1", lancamentoDespesa.ValPagto1);
            conexao.AdicionarParametrosValue("@ValPagto2", lancamentoDespesa.ValPagto2);
            conexao.AdicionarParametrosValue("@ValPagto3", lancamentoDespesa.ValPagto3);
            conexao.AdicionarParametrosValue("@SeqParc", lancamentoDespesa.SeqParc);

            //if (lancamentoDespesa.IdMetaCat > 0 )
            //{
            //    conexao.AdicionarParametrosValue("@IdMetaCat", lancamentoDespesa.IdMetaCat);
            //}

            //if (lancamentoDespesa.DataPagto == null)
            //{
            //    conexao.AdicionarParametrosValue("@DataPagto", "1900-01-01");
            //}
            //else
            //{
            //    conexao.AdicionarParametrosValue("@DataPagto", lancamentoDespesa.DataPagto);
            //}

            if (lancamentoDespesa.PagRel == "Não")
            {
                conexao.AdicionarParametrosValue("@DataPagto", "1900-01-01");
            }
            else
            {
                conexao.AdicionarParametrosValue("@DataPagto", lancamentoDespesa.DataPagto);
            }
        }

        private void ParametrosConsultarPesquisar(LancamentoDespesa_C lancamentoDespesa_C, CommandType commandType, string text)
        {
            DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);
            foreach (DataRow linha in dt.Rows)
            {
                LancamentoDespesa lancamentoDespesa = new LancamentoDespesa();
                lancamentoDespesa.IdDesp = Convert.ToInt32(linha["Id_Desp"]);
                lancamentoDespesa.IdPagto = Convert.ToInt32(linha["Id_Pagto"]);
                lancamentoDespesa.DataDesp = Convert.ToDateTime(linha["Data_Desp"]);
                lancamentoDespesa.CodDesp = Convert.ToInt32(linha["Cod_Desp"]);
                lancamentoDespesa.DescDesp = Convert.ToString(linha["Desc_Desp"]);
                lancamentoDespesa.DetDesp = Convert.ToString(linha["Det_Desp"]);
                lancamentoDespesa.CodCat = Convert.ToInt32(linha["Cod_Cat"]);
                lancamentoDespesa.CatDesp = Convert.ToString(linha["Cat_Desp"]);
                lancamentoDespesa.FaturaCartao = Convert.ToBoolean(linha["Fatura_Cartao"]);
                lancamentoDespesa.DetDesp = Convert.ToString(linha["Det_Desp"]);
                lancamentoDespesa.CodComp = Convert.ToInt32(linha["Cod_Comp"]);
                lancamentoDespesa.NomComp = Convert.ToString(linha["Nom_Comp"]);
                lancamentoDespesa.PagRel = Convert.ToString(linha["Pag_Rel"]);
                lancamentoDespesa.ValDesp = Convert.ToDouble(linha["Val_Desp"]);
                lancamentoDespesa.ValDesc = Convert.ToDouble(linha["Val_Desc"]);
                lancamentoDespesa.ValJuros = Convert.ToDouble(linha["Val_Juros"]);
                lancamentoDespesa.ValPagto1 = Convert.ToDouble(linha["Val_Pagto1"]);
                lancamentoDespesa.ValPagto2 = Convert.ToDouble(linha["Val_Pagto2"]);
                lancamentoDespesa.ValPagto3 = Convert.ToDouble(linha["Val_Pagto3"]);
                lancamentoDespesa.ValTotal = Convert.ToDouble(linha["Val_Total"]);
                lancamentoDespesa.PagRecor = Convert.ToString(linha["Pag_Recor"]);
                lancamentoDespesa.QtdRecor = Convert.ToInt32(linha["Qtd_Recor"]);
                lancamentoDespesa.NumRecor = Convert.ToInt32(linha["Num_Recor"]);
                lancamentoDespesa.SeqRecor = Convert.ToInt32(linha["Seq_Recor"]);
                lancamentoDespesa.PagParc = Convert.ToString(linha["Pag_Parc"]);
                lancamentoDespesa.SeqLancPagto = Convert.ToInt32(linha["Seq_Lanc_Pagto"]);
                lancamentoDespesa.CodPagto1 = Convert.ToInt32(linha["Cod_Pagto1"]);
                lancamentoDespesa.CodPagto2 = Convert.ToInt32(linha["Cod_Pagto2"]);
                lancamentoDespesa.CodPagto3 = Convert.ToInt32(linha["Cod_Pagto3"]);
                lancamentoDespesa.NomPagto1 = Convert.ToString(linha["Pagto1"]);
                lancamentoDespesa.NomPagto2 = Convert.ToString(linha["Pagto2"]);
                lancamentoDespesa.NomPagto3 = Convert.ToString(linha["Pagto3"]);
                lancamentoDespesa.TipoPagto1 = Convert.ToString(linha["TipoPagto1"]);
                lancamentoDespesa.TipoPagto2 = Convert.ToString(linha["TipoPagto2"]);
                lancamentoDespesa.TipoPagto3 = Convert.ToString(linha["TipoPagto3"]);
                lancamentoDespesa.DataPagto = Convert.ToDateTime(linha["Data_Pagto"]);
                lancamentoDespesa.DataVenc = Convert.ToDateTime(linha["Data_Venc"]);
                lancamentoDespesa.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                lancamentoDespesa.UserLanc = Convert.ToString(linha["UserLanc"]);
                lancamentoDespesa.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                lancamentoDespesa.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                lancamentoDespesa.UserAlt = Convert.ToString(linha["UserAlt"]);
                lancamentoDespesa.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                lancamentoDespesa_C.Add(lancamentoDespesa);
            }
        }

        public void Inserir(LancamentoDespesa lancamentoDespesa)
        {
            conexao.LimparParametros();
            strSql.Append(" INSERT INTO pagamento(Id_Pagto, Id_Desp, Data_Venc, Pag_Parc, Qtd_Parc, Num_Parc, Seq_Parc, Seq_Lanc_Pagto,");
            strSql.Append(" Pag_Rel, Data_Pagto, Cod_Pagto1, Cod_Pagto2, Cod_Pagto3, Val_Desp, Val_Desc, Val_Juros, Val_Total, Val_Pagto1, Val_Pagto2, Val_Pagto3 )");
            strSql.Append(" VALUES (@IdPagto, @IdDesp, @DataVenc, @PagParc, @QtdParc, @NumParc, @SeqParc, @SeqLancPagto, @PagRel, @DataPagto,");
            strSql.Append(" @CodPagto1, @CodPagto2, @CodPagto3, @ValDesp, @ValDesc, @ValJuros, @ValTotal, @ValPagto1, @ValPagto2, @ValPagto3 )");
            ParametrosInserirAlterar(lancamentoDespesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(LancamentoDespesa lancamentoDespesa)
        {
            conexao.LimparParametros();
            strSql.Append(" UPDATE pagamento SET Id_Desp = @IdDesp, Cod_Pagto1 = @CodPagto1, Cod_Pagto2 = @CodPagto2,");
            strSql.Append(" Cod_Pagto3 = @CodPagto3, Pag_Rel = @PagRel, Pag_Parc = @PagParc, Data_Venc = @DataVenc,");
            strSql.Append(" Data_Pagto = @DataPagto, Val_Desp = @ValDesp, Val_Desc = @ValDesc, Val_Juros = @ValJuros,");
            strSql.Append(" Val_Total = @ValTotal, Val_Pagto1 = @ValPagto1, Val_Pagto2 = @ValPagto2, Val_Pagto3 = @ValPagto3");
            strSql.Append(" WHERE Id_Pagto =" + lancamentoDespesa.IdPagto);
            ParametrosInserirAlterar(lancamentoDespesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM pagamento WHERE Id_Pagto = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirTodosPagto(int codigo)
        {
            strSql.Append(" DELETE FROM pagamento WHERE Seq_Lanc_Pagto =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirTodosNaoPagos(int codigo)
        {
            strSql.Append(" DELETE FROM pagamento WHERE Seq_Lanc_Pagto =" + codigo + "and Pag_Rel = 'Não'");
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }
    
        public List<LancamentoDespesa> LancamentosNaoPagos(int codigo)
        {
            List<LancamentoDespesa> lancamentoDespesas = new List<LancamentoDespesa>();
            using (SqlConnection cx = new SqlConnection(DadosDaConexao.StringDaConexao))
            {
                cx.Open();

                string sql = string.Format(" Select ID_Desp from lancamento_despesa WHERE ID_Desp IN ( SELECT ID_Desp FROM pagamento WHERE Seq_Lanc_Pagto = @ID AND Pag_Rel = 'Não')");

                using (SqlCommand cmd = new SqlCommand(sql, cx))
                {
                    cmd.Parameters.Add(new SqlParameter("@ID", codigo));

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lancamentoDespesas.Add(new LancamentoDespesa
                        {
                            IdDesp = Convert.ToInt32(reader["ID_Desp"])
                        });
                    }
                }
                cx.Close();
            }
            return lancamentoDespesas;
        }

        public int SequenceIdPgto()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Pagto] as resultado");
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "resultado"));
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

        public int SequenceIdParc()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Parc] as resultado");
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "resultado"));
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
        public int ContRecorNaoPagas(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT Count (Seq_Lanc_Pagto) as Agrup FROM pagamento WHERE Seq_Lanc_Pagto =" + codigo + "and Pag_Rel = 'Não'");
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

        public LancamentoDespesa_C Consultas(DateTime? dataVenc, int tipoConsulta, int? codigo, string nome, int? listarTodos)
        {
            /*
            tipoConsulta
            0 Consulta de Lançamentos Despesas
            1 Consulta Painel Despesa Vencidas
            */
            LancamentoDespesa_C lancamentoDespesa_C = new LancamentoDespesa_C();
            var data = "01-01-1900";
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            var dataTodos = "1900";
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado
            var dataFiltroDesp = DateTime.Now.Year.ToString();
            StringBuilder listar = new StringBuilder();

            #region Conversão de datas
            DateTime dtPagto = Convert.ToDateTime(data);
            string dtpagtoUs = dtPagto.ToString("yyyy-MM-dd");

            DateTime sDataVencConv = Convert.ToDateTime(dataVenc);
            string dataVencUS = sDataVencConv.ToString("yyyy-MM-dd");
            #endregion

            listar.Append(" SELECT ld.ID_Desp, YEAR (ld.Data_Desp) as filtro_data, ld.Data_Desp,  desp.Desc_Desp, cat.Cat_Desp, cat.Fatura_Cartao, ld.Det_Desp, comp.Nom_Comp, pd.Pag_Rel, pd.Val_Desp,");
            listar.Append(" pd.Val_Desc, pd.Val_Juros, pd.Val_Pagto1, fp1.Nom_Pagto as Pagto1, fp1.Tipo_Pagto as TipoPagto1, pd.Val_Pagto2, fp2.Nom_Pagto as Pagto2, fp2.Tipo_Pagto as TipoPagto2, pd.Val_Pagto3,");
            listar.Append(" fp3.Nom_Pagto as Pagto3, fp3.Tipo_Pagto as TipoPagto3, pd.Val_Total, ld.Pag_Recor, pd.Pag_Parc, pd.Data_Venc, pd.Data_Pagto, ld.Cod_User_Lanc,");
            listar.Append(" uslanc.Login as UserLanc, ld.Data_Lanc, ld.Cod_User_Alt, usAlt.Login as UserAlt, ld.Data_Alt, pd.Qtd_Parc, pd.Num_Parc,");
            listar.Append(" ld.Qtd_Recor, ld.Num_Recor, ld.Seq_Recor, ld.Cod_Cat, ld.Cod_Comp, pd.Cod_Pagto1, pd.Cod_Pagto2, pd.Cod_Pagto3,");
            listar.Append(" pd.Id_Pagto, ld.Cod_Desp, pd.Num_Parc, pd.Qtd_Parc, pd.Seq_Parc, ld.Seq_Lanc_Pagto, pd.Id_Meta_Cat FROM lancamento_despesa AS ld");
            listar.Append(" JOIN categoria AS cat ON ld.Cod_Cat = cat.Cod_Cat");
            listar.Append(" JOIN despesa AS desp ON ld.Cod_Desp = desp.Cod_Desp");
            listar.Append(" JOIN comprador AS comp ON ld.Cod_Comp = comp.Cod_Comp");
            listar.Append(" JOIN pagamento as pd ON ld.ID_Desp = pd.Id_Desp");
            listar.Append(" JOIN usuario as usAlt ON ld.Cod_User_Alt = usAlt.Cod_User");
            listar.Append(" LEFT JOIN forma_pagamento as fp1 ON pd.Cod_Pagto1 = fp1.Cod_Pagto");
            listar.Append(" LEFT JOIN forma_pagamento as fp2 ON pd.Cod_Pagto2 = fp2.Cod_Pagto");
            listar.Append(" LEFT JOIN forma_pagamento as fp3 ON pd.Cod_Pagto3 = fp3.Cod_Pagto");
            listar.Append(" LEFT JOIN usuario as uslanc ON ld.Cod_User_Lanc = uslanc.Cod_User");
            listar.Append(" WHERE 1 = 1");

            if (tipoConsulta == 0)
            {
                if ((codigo != null))
                {
                    listar.AppendFormat(" AND ld.ID_Desp = {0}", codigo);
                    if (listarTodos == 0)
                    {
                        listar.Append(" AND (CONVERT(nvarchar(4), pd.Data_Venc, 112) = " + dataFiltroDesp + ")");
                        listar.Append(" ORDER BY ld.Data_Desp DESC");
                    }
                    else
                    {
                        listar.Append(" ORDER BY pd.Data_Venc desc");
                    }
                }
                else
                {
                    if ((nome != ""))
                    {
                        listar.Append(" AND (desp.Desc_Desp LIKE '%' +'" + nome + "' +'%') OR (ld.Det_Desp LIKE '%' +'" + nome + "' +'%')  ");
                        if (listarTodos == 0)
                        {
                            listar.Append(" AND (CONVERT(nvarchar(4), pd.Data_Venc, 112) = " + dataFiltroDesp + ")");
                            listar.Append(" ORDER BY ld.Data_Desp DESC");
                        }
                        else
                        {
                            listar.Append(" ORDER BY pd.Data_Venc desc");
                        }
                    }
                }

                if (string.IsNullOrEmpty(nome) && string.IsNullOrWhiteSpace(nome) && codigo == null)
                {
                    if (listarTodos == 0)
                    {
                        listar.Append(" AND (CONVERT(nvarchar(4), pd.Data_Venc, 112) = " + dataFiltroDesp + ")");
                        listar.Append(" ORDER BY ld.Data_Desp DESC");
                    }
                    else
                    {
                        listar.Append(" ORDER BY pd.Data_Venc desc");
                    }
                }

            }
            else if (tipoConsulta == 1)
            {
                listar.AppendFormat(" AND pd.Pag_Rel = 'Não'");
                listar.AppendFormat(" AND pd.Val_Total > 0.01 ");
                listar.AppendFormat(" AND pd.Data_Venc BETWEEN '" + dtpagtoUs + "' AND " + "'" + dataVencUS + "'");
                listar.AppendFormat(" ORDER BY pd.Data_Venc;");
            }

            ParametrosConsultarPesquisar(lancamentoDespesa_C, CommandType.Text, listar.ToString());
            return lancamentoDespesa_C;
        }

        public LancamentoDespesa_C CarregaDadosPainelDespesa(PainelDespesa painelDespesa)
        {
            LancamentoDespesa_C lancamentoDespesa_C = new LancamentoDespesa_C();
            StringBuilder listar = new StringBuilder();

            var datafiltro = DateTime.Now.Year.ToString().Substring(4);
#pragma warning disable CS0219 // A variável é atribuída, mas seu valor nunca é usado
            int filtroEspecifico = 0;
#pragma warning restore CS0219 // A variável é atribuída, mas seu valor nunca é usado

            #region Conversão de datas
            var dataIniPagto = painelDespesa.DataIniPagto;
            var dataFimPagto = painelDespesa.DataFimPagto;
            DateTime dataIniPagtoConv = Convert.ToDateTime(dataIniPagto);
            DateTime dataFimPagtoConv = Convert.ToDateTime(dataFimPagto);
            string dataIniPagtoUS = dataIniPagtoConv.ToString("yyyy-MM-dd");
            string dataFimPagtoUS = dataFimPagtoConv.ToString("yyyy-MM-dd");

            var dataIniDesp = painelDespesa.DataIniDesp;
            var dataFimDesp = painelDespesa.DataFimDesp;
            DateTime dataIniDespConv = Convert.ToDateTime(dataIniDesp);
            DateTime dataFimDespConv = Convert.ToDateTime(dataFimDesp);
            string dataIniDespUS = dataIniDespConv.ToString("yyyy-MM-dd");
            string dataFimDespUS = dataFimDespConv.ToString("yyyy-MM-dd");

            var dataIniVenc = painelDespesa.DataIniVenc;
            var dataFimVenc = painelDespesa.DataFimVenc;
            DateTime dataIniVencConv = Convert.ToDateTime(dataIniVenc);
            DateTime dataFimVencConv = Convert.ToDateTime(dataFimVenc);
            string dataIniVencUS = dataIniVencConv.ToString("yyyy-MM-dd");
            string dataFimVencUS = dataFimVencConv.ToString("yyyy-MM-dd");
            #endregion

            try
             {
                listar.Append(" SELECT ld.ID_Desp, ld.Data_Desp, desp.Desc_Desp, cat.Cat_Desp, cat.Fatura_Cartao, ld.Det_Desp, comp.Nom_Comp, pd.Pag_Rel, pd.Val_Desp,");
                listar.Append(" pd.Val_Desc, pd.Val_Juros, pd.Val_Pagto1, fp1.Nom_Pagto as Pagto1, fp1.Tipo_Pagto as TipoPagto1, pd.Val_Pagto2, fp2.Nom_Pagto as Pagto2, fp2.Tipo_Pagto as TipoPagto2, pd.Val_Pagto3,");
                listar.Append(" fp3.Nom_Pagto as Pagto3, fp3.Tipo_Pagto as TipoPagto3, pd.Val_Total, ld.Pag_Recor, pd.Pag_Parc, pd.Data_Venc, pd.Data_Pagto, ld.Cod_User_Lanc,");
                listar.Append(" uslanc.Login as UserLanc, ld.Data_Lanc, ld.Cod_User_Alt, usAlt.Login as UserAlt, ld.Data_Alt, pd.Qtd_Parc, pd.Num_Parc,");
                listar.Append(" ld.Qtd_Recor, ld.Num_Recor, ld.Seq_Recor, ld.Cod_Cat, ld.Cod_Comp, pd.Cod_Pagto1, pd.Cod_Pagto2, pd.Cod_Pagto3,");
                listar.Append(" pd.Id_Pagto, ld.Cod_Desp, pd.Num_Parc, pd.Qtd_Parc, pd.Seq_Parc, ld.Seq_Lanc_Pagto, pd.Id_Meta_Cat FROM lancamento_despesa AS ld");
                listar.Append(" JOIN categoria AS cat ON ld.Cod_Cat = cat.Cod_Cat");
                listar.Append(" JOIN despesa AS desp ON ld.Cod_Desp = desp.Cod_Desp");
                listar.Append(" JOIN comprador AS comp ON ld.Cod_Comp = comp.Cod_Comp");
                listar.Append(" JOIN pagamento as pd ON ld.ID_Desp = pd.Id_Desp");
                listar.Append(" JOIN usuario as usAlt ON ld.Cod_User_Alt = usAlt.Cod_User");
                listar.Append(" LEFT JOIN forma_pagamento as fp1 ON pd.Cod_Pagto1 = fp1.Cod_Pagto");
                listar.Append(" LEFT JOIN forma_pagamento as fp2 ON pd.Cod_Pagto2 = fp2.Cod_Pagto");
                listar.Append(" LEFT JOIN forma_pagamento as fp3 ON pd.Cod_Pagto3 = fp3.Cod_Pagto");
                listar.Append(" LEFT JOIN usuario as uslanc ON ld.Cod_User_Lanc = uslanc.Cod_User");
                listar.Append(" WHERE 1 = 1");
                if (painelDespesa != null)
                {
                    if (painelDespesa.IdDesp > 0)
                    {
                        listar.AppendFormat(" AND ld.ID_Desp  = {0}", painelDespesa.IdDesp);
                        filtroEspecifico = 1;
                    }
                    if (painelDespesa.CodComp > 0)
                    {
                        listar.AppendFormat(" AND ld.Cod_Comp  = {0}", painelDespesa.CodComp);
                        filtroEspecifico = 1;
                    }
                    if (painelDespesa.CodCat > 0)
                    {
                        listar.AppendFormat(" AND ld.Cod_Cat  = {0}", painelDespesa.CodCat);
                        filtroEspecifico = 1;
                    }

                    if (painelDespesa.CodDesp > 0)
                    {
                        listar.AppendFormat(" AND ld.Cod_Desp  = {0}", painelDespesa.CodDesp);
                        filtroEspecifico = 1;
                    }

                    if (painelDespesa.AnoDesp != null)
                    {
                        listar.AppendFormat(" AND YEAR(pd.Data_Venc) = " + painelDespesa.AnoDesp);
                    }

                    //if (painelDespesa.MesDesp != null)
                    //{
                    //    listar.AppendFormat(" AND MONTH(ld.Data_Desp) = " + painelDespesa.MesDesp);
                    //}

                    //if (painelDespesa.MesVenc != null)
                    //{
                    //    listar.AppendFormat(" AND MONTH(pd.Data_Venc) = " + painelDespesa.MesVenc);
                    //}

                    if (painelDespesa.MesDesp == null && painelDespesa.DataIniDesp == null && painelDespesa.DataFimDesp == null
                        && painelDespesa.DataIniDesp == null && painelDespesa.DataFimDesp == null && painelDespesa.DataIniVenc == null && painelDespesa.DataFimVenc == null
                        && painelDespesa.AnoDesp != null)
                    {
                        listar.AppendFormat(" AND YEAR(pd.Data_Venc) = " + painelDespesa.AnoDesp);
                    }

                    if (painelDespesa.MesDesp == null && painelDespesa.DataIniDesp == null && painelDespesa.DataFimDesp == null
                        && painelDespesa.DataIniDesp == null && painelDespesa.DataFimDesp == null && painelDespesa.DataIniVenc == null && painelDespesa.DataFimVenc == null
                        && painelDespesa.MesVenc != null)
                    {
                        listar.AppendFormat(" AND MONTH(pd.Data_Venc) = " + painelDespesa.MesVenc);
                    }

                    if (painelDespesa.DataIniDesp != null && painelDespesa.DataFimDesp != null)
                    {
                        listar.AppendFormat(" AND ld.Data_Desp BETWEEN '{0}' and '{1}'", dataIniDespUS, dataFimDespUS);
                    }

                    if (painelDespesa.DataIniPagto != null && painelDespesa.DataFimPagto != null)
                    {
                        listar.AppendFormat(" AND pd.Data_Pagto BETWEEN '{0}' and '{1}'", dataIniPagtoUS, dataFimPagtoUS);
                    }

                    if (painelDespesa.DataIniVenc != null && painelDespesa.DataFimVenc != null)
                    {
                        listar.AppendFormat(" AND pd.Data_Venc BETWEEN '{0}' and '{1}'", dataIniVencUS, dataFimVencUS);
                    }
                    if (!string.IsNullOrEmpty(painelDespesa.CatDesp))
                    {
                        listar.AppendFormat(" AND cat.Cat_Desp LIKE '%{0}%'", painelDespesa.CatDesp);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.DescDesp))
                    {
                        listar.AppendFormat(" AND desp.Desc_Desp LIKE '%{0}%'", painelDespesa.DescDesp);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.DetDesp))
                    {
                        listar.AppendFormat(" AND ld.Det_Desp LIKE '%{0}%'", painelDespesa.DetDesp);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.PagRecor))
                    {
                        listar.AppendFormat(" AND ld.Pag_Recor LIKE '%{0}%'", painelDespesa.PagRecor);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.PagParc))
                    {
                        listar.AppendFormat(" AND pd.Pag_Parc LIKE '%{0}%'", painelDespesa.PagParc);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.NomComp))
                    {
                        listar.AppendFormat(" AND comp.Nom_Comp LIKE '%{0}%'", painelDespesa.NomComp);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.NomePagto))
                    {
                        listar.AppendFormat(" AND fp1.Nom_Pagto LIKE '%{0}%'", painelDespesa.NomePagto);
                        listar.AppendFormat(" OR fp2.Nom_Pagto LIKE '%{0}%'", painelDespesa.NomePagto);
                        listar.AppendFormat(" OR fp3.Nom_Pagto LIKE '%{0}%'", painelDespesa.NomePagto);
                        filtroEspecifico = 1;
                    }

                    if (painelDespesa.FaturaCartao == false)
                    {
                        listar.AppendFormat(" AND cat.Fatura_Cartao = 0 ");
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.PagRel))
                    {
                        if (painelDespesa.PagRel != "Todos")
                        {
                            listar.AppendFormat(" AND pd.Pag_Rel LIKE '%{0}%'", painelDespesa.PagRel);
                        }
                        else
                        {
                            listar.AppendFormat(" AND pd.Pag_Rel IN ('Sim', 'Não')");
                        }

                    }

                    if (painelDespesa.CodPagto > 0)
                    {
                        listar.AppendFormat(" AND Cod_Pagto1 = {0}", painelDespesa.CodPagto);
                        listar.AppendFormat(" OR  Cod_Pagto2 = {0}", painelDespesa.CodPagto);
                        listar.AppendFormat(" OR  Cod_Pagto3 = {0}", painelDespesa.CodPagto);
                        filtroEspecifico = 1;
                    }

                    if (!string.IsNullOrEmpty(painelDespesa.TipoPagto) || !string.IsNullOrWhiteSpace(painelDespesa.TipoPagto))
                    {
                        if (painelDespesa.TipoPagto == "Sim")
                        {
                            listar.AppendFormat(" AND (fp1.Tipo_Pagto = 1");
                            listar.AppendFormat(" OR  fp2.Tipo_Pagto = 1");
                            listar.AppendFormat(" OR  fp3.Tipo_Pagto = 1)");
                        }
                        else if (painelDespesa.TipoPagto == "Não")
                        {
                            listar.AppendFormat(" AND (fp1.Tipo_Pagto = 0");
                            listar.AppendFormat(" OR  fp2.Tipo_Pagto = 0");
                            listar.AppendFormat(" OR  fp3.Tipo_Pagto = 0)");
                        }
                        filtroEspecifico = 1;
                    }
                }
                else
                {
                    listar.AppendFormat(" SELECT YEAR(Data_Desp) FROM lancamento_despesa where Data_Desp =" + datafiltro);

                    if (painelDespesa.IdDesp > 0) listar.AppendFormat(" AND ld.ID_Desp  = {0}", painelDespesa.IdDesp);
                    if (painelDespesa.CodComp > 0) listar.AppendFormat(" AND ld.Cod_Comp  = {0}", painelDespesa.CodComp);
                    if (painelDespesa.CodCat > 0) listar.AppendFormat(" AND ld.Cod_Cat  = {0}", painelDespesa.CodCat);
                    if (painelDespesa.CodDesp > 0) listar.AppendFormat(" AND ld.Cod_Desp  = {0}", painelDespesa.CodDesp);

                    if (painelDespesa.CodPagto > 0)
                    {
                        listar.AppendFormat(" AND Cod_Pagto1 LIKE '%{0}%'", painelDespesa.CodPagto);
                        listar.AppendFormat(" OR Cod_Pagto2 LIKE '%{0}%'", painelDespesa.CodPagto);
                        listar.AppendFormat(" OR Cod_Pagto3 LIKE '%{0}%'", painelDespesa.CodPagto);
                    }

                    if (painelDespesa.DataIniDesp != null && painelDespesa.DataFimDesp != null)
                        listar.AppendFormat(" AND ld.Data_Desp BETWEEN '{0}' and '{1}'", painelDespesa.DataIniDesp.Value.ToShortDateString(), painelDespesa.DataFimDesp.Value.ToShortDateString());

                    if (painelDespesa.DataIniPagto != null && painelDespesa.DataFimPagto != null)
                        listar.AppendFormat(" AND pd.Data_Pagto BETWEEN '{0}' and '{1}'", painelDespesa.DataIniPagto.Value.ToShortDateString(), painelDespesa.DataFimPagto.Value.ToShortDateString());

                    if (painelDespesa.DataIniVenc != null && painelDespesa.DataFimVenc != null)
                        listar.AppendFormat(" AND pd.Data_Venc BETWEEN '{0}' and '{1}'", painelDespesa.DataIniVenc.Value.ToShortDateString(), painelDespesa.DataFimVenc.Value.ToShortDateString());

                    if (!string.IsNullOrEmpty(painelDespesa.CatDesp))
                        listar.AppendFormat(" AND cat.Cat_Desp LIKE '%{0}%'", painelDespesa.CatDesp);

                    if (!string.IsNullOrEmpty(painelDespesa.DescDesp))
                        listar.AppendFormat(" AND desp.Desc LIKE '%{0}%'", painelDespesa.DescDesp);

                    if (!string.IsNullOrEmpty(painelDespesa.DetDesp))
                        listar.AppendFormat(" AND ld.Det_Desp LIKE '%{0}%'", painelDespesa.DetDesp);

                    if (!string.IsNullOrEmpty(painelDespesa.PagRel))
                        listar.AppendFormat(" AND pd.Pag_Rel LIKE '%{0}%'", painelDespesa.PagRel);

                    if (!string.IsNullOrEmpty(painelDespesa.PagRecor))
                        listar.AppendFormat(" AND ld.Pag_Recor LIKE '%{0}%'", painelDespesa.PagRecor);

                    if (!string.IsNullOrEmpty(painelDespesa.PagParc))
                        listar.AppendFormat(" AND pd.Pag_Parc LIKE '%{0}%'", painelDespesa.PagParc);

                    if (!string.IsNullOrEmpty(painelDespesa.NomComp))
                        listar.AppendFormat(" AND comp.Nom_Comp LIKE '%{0}%'", painelDespesa.NomComp);

                    if (!string.IsNullOrEmpty(painelDespesa.NomePagto))
                    {
                        listar.AppendFormat(" AND fp1.Nom_Pagto LIKE '%{0}%'", painelDespesa.NomePagto);
                        listar.AppendFormat(" OR fp2.Nom_Pagto LIKE '%{0}%'", painelDespesa.NomePagto);
                        listar.AppendFormat(" OR fp3.Nom_Pagto LIKE '%{0}%'", painelDespesa.NomePagto);
                    }
                }

                ParametrosConsultarPesquisar(lancamentoDespesa_C, CommandType.Text, listar.ToString());
                return lancamentoDespesa_C;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
    }
}

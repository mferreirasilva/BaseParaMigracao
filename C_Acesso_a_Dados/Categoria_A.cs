using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;


namespace C_Acesso_a_Dados
{
    public class Categoria_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Categoria_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(Categoria_Meta categoriaMeta)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("@CodCat", categoriaMeta.IdCat);
            conexao.AdicionarParametros("@CatDesp", categoriaMeta.Descricao);
            conexao.AdicionarParametros("@Ativo", categoriaMeta.Ativo);
            conexao.AdicionarParametros("@FaturaCartao", categoriaMeta.FaturaCartao);
            conexao.AdicionarParametros("@CodUserLanc", categoriaMeta.UserLanc);
            conexao.AdicionarParametros("@DataLanc", categoriaMeta.DtLanc);
            conexao.AdicionarParametros("@CodUserAlt", categoriaMeta.UserAlt);
            conexao.AdicionarParametros("@DataAlt", categoriaMeta.DtAlt);
        }

        private void ParametrosIncluirAlterarMeta(Categoria_Meta categoriaMeta)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("@IdMeta", categoriaMeta.IdMeta);
            conexao.AdicionarParametros("@CodCat", categoriaMeta.IdCat);
            conexao.AdicionarParametros("@ValorMeta", categoriaMeta.ValorMeta);
            conexao.AdicionarParametros("@DataIniMeta", categoriaMeta.DataMeta);
            conexao.AdicionarParametros("@NumRecor", categoriaMeta.NumRecor);
            conexao.AdicionarParametros("@IdRecor", categoriaMeta.IdRecor);
            conexao.AdicionarParametros("@CodEmpr", categoriaMeta.CodEmpr);
            conexao.AdicionarParametros("@CodUserLancMeta", categoriaMeta.UserLanc);
            conexao.AdicionarParametros("@DataLancMeta", categoriaMeta.DtLanc);
            conexao.AdicionarParametros("@CodUserAltMeta", categoriaMeta.UserAlt);
            conexao.AdicionarParametros("@DataAltMeta", categoriaMeta.DtAlt);
        }

        public void Inserir(Categoria_Meta categoriaMeta)
        {
            strSql.Append(" INSERT INTO categoria(Cod_Cat, Cat_Desp, Ativo, Fatura_Cartao, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodCat, @CatDesp, @Ativo, @FaturaCartao, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(categoriaMeta);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Inserir_Meta(Categoria_Meta categoriaMeta)
        {
            strSql.Append(" INSERT INTO categoria_meta(Id_Meta, Cod_Cat, Valor_Meta, Data_Ini_Meta, Num_Recor, Id_Recor, Cod_Empr, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @IdMeta, @CodCat, @ValorMeta, @DataIniMeta, @NumRecor, @IdRecor, @CodEmpr, @CodUserLancMeta, @DataLancMeta, @CodUserAltMeta, @DataAltMeta)");
            ParametrosIncluirAlterarMeta(categoriaMeta);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Categoria_Meta categoriaMeta)
        {
            strSql.Append(" UPDATE categoria SET Cat_Desp = @CatDesp, Ativo = @Ativo, Fatura_Cartao = @FaturaCartao, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc, Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt");
            strSql.Append(" WHERE Cod_Cat =" + categoriaMeta.IdCat);
            ParametrosIncluirAlterar(categoriaMeta);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar_Meta(Categoria_Meta categoriaMeta)
        {
            strSql.Append(" UPDATE categoria_meta SET Valor_Meta = @ValorMeta, Cod_User_Alt = @CodUserAltMeta, Data_Alt = @DataAltMeta");
            strSql.Append(" WHERE Id_Meta = " + categoriaMeta.IdMeta);
            if (categoriaMeta.CodEmpr > 0)
            {
                strSql.Append(" AND Cod_Empr = " + categoriaMeta.CodEmpr);
            }
            ParametrosIncluirAlterarMeta(categoriaMeta);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar_Meta_Recor(Categoria_Meta categoriaMeta)
        {
            //var anoFiltro = DateTime.Now.Year.ToString();
            int anoFiltro = Convert.ToInt32(categoriaMeta.DataMeta.Year.ToString());
            //var mesFiltro = DateTime.Now.Month.ToString();
            int mesFiltro = Convert.ToInt32(categoriaMeta.DataMeta.Month.ToString());
            strSql.Append(" UPDATE categoria_meta SET Valor_Meta = @ValorMeta, Cod_User_Alt = @CodUserAltMeta, Data_Alt = @DataAltMeta");
            //strSql.Append(" WHERE Id_Meta = " + categoriaMeta.IdMeta);
            strSql.Append(" WHERE Id_Recor = " + categoriaMeta.IdRecor);
            strSql.Append(" AND YEAR(Data_Ini_Meta)>= " + anoFiltro);
            strSql.Append(" AND MONTH(Data_Ini_Meta)>= " + mesFiltro);
            if (categoriaMeta.CodEmpr > 0)
            {
                strSql.Append(" AND Cod_Empr = " + categoriaMeta.CodEmpr);
            }

            ParametrosIncluirAlterarMeta(categoriaMeta);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE categoria WHERE Cod_Cat =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir_Meta(Categoria_Meta categoriaMeta)
        {
            strSql.Append(" DELETE categoria_meta WHERE Id_Meta = " + categoriaMeta.IdMeta);
            if (categoriaMeta.CodEmpr > 0)
            {
                strSql.Append(" AND Cod_Empr = " + categoriaMeta.CodEmpr);
            }

            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }


        public void Excluir_Meta_Recor(Categoria_Meta categoriaMeta)
        {
            int anoFiltro = Convert.ToInt32(categoriaMeta.DataMeta.Year.ToString());
            int mesFiltro = Convert.ToInt32(categoriaMeta.DataMeta.Month.ToString());

            strSql.Append(" DELETE categoria_meta WHERE Id_Recor = " + categoriaMeta.IdRecor);
            strSql.Append(" AND YEAR(Data_Ini_Meta)>= " + anoFiltro);
            strSql.Append(" AND MONTH(Data_Ini_Meta)>= " + mesFiltro);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }
        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Categoria] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public int SequenceIdMeta()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Categora_Meta] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public int SequenceIdRecor()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Recor] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public Categoria_Meta_C Pesquisa(int? codigo, string nome, int ativo)
        {
            strSql.Append(" select * from categoria cat WHERE 1 = 1 ");

            if (codigo > 0)
            {
                strSql.AppendFormat(" AND cat.Cod_Cat LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND cat.Cat_Desp LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND cat.Ativo = {0}", ativo);
            }
            strSql.Append(" Order BY cat.Cat_Desp");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var categoriaMetaC = new Categoria_Meta_C();
            foreach (DataRow linha in dt.Rows)
            {
                var categoriaMeta = new Categoria_Meta();
                categoriaMeta.IdCat = Convert.ToInt32(linha["Cod_Cat"]);
                categoriaMeta.Descricao = Convert.ToString(linha["Cat_Desp"]);
                categoriaMeta.Ativo = Convert.ToBoolean(linha["Ativo"]);
                categoriaMeta.FaturaCartao = Convert.ToBoolean(linha["Fatura_Cartao"]);
                categoriaMeta.UserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                categoriaMeta.DtLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                categoriaMeta.UserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                categoriaMeta.DtAlt = Convert.ToDateTime(linha["Data_Alt"]);
                categoriaMetaC.Add(categoriaMeta);
            }
            return categoriaMetaC;
        }

        public Categoria_Meta_C CarregaMeta(Categoria_Meta categoria_Meta)
        {
            string anoMeta = DateTime.Now.Year.ToString();

            strSql.Append(" select cat.*, empr.Abrev_Empr from categoria_meta cat left join empresa empr on cat.Cod_Empr = empr.Cod_Empr where cat.Cod_Cat = " + categoria_Meta.IdCat);
            if (categoria_Meta.CodEmpr > 0)
            {
                strSql.Append(" AND cat.Cod_Empr = " + categoria_Meta.CodEmpr);
            }

            if (categoria_Meta.CarregarTodos == false)
            {
                strSql.Append(" AND YEAR(cat.data_ini_meta) = " + anoMeta);
            }

            strSql.Append(" Order BY cat.Cod_Cat, Data_Ini_Meta desc ");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var categoriaMetaC = new Categoria_Meta_C();
            foreach (DataRow linha in dt.Rows)
            {
                var categoriaMeta = new Categoria_Meta();
                categoriaMeta.IdMeta = Convert.ToInt32(linha["Id_Meta"]);
                categoriaMeta.IdCat = Convert.ToInt32(linha["Cod_Cat"]);
                categoriaMeta.ValorMeta = Convert.ToDouble(linha["Valor_Meta"]);
                categoriaMeta.DataMeta = Convert.ToDateTime(linha["Data_Ini_Meta"]);
                categoriaMeta.NumRecor = Convert.ToInt32(linha["Num_Recor"]);
                categoriaMeta.IdRecor = Convert.ToInt32(linha["Id_Recor"]);
                categoriaMeta.CodEmpr = Convert.ToInt32(linha["Cod_Empr"]);
                categoriaMeta.AbrevEmpr = Convert.ToString(linha["Abrev_Empr"]);
                categoriaMeta.UserLancMeta = Convert.ToInt32(linha["Cod_User_Lanc"]);
                categoriaMeta.DtLancMeta = Convert.ToDateTime(linha["Data_Lanc"]);
                categoriaMeta.UserAltMeta = Convert.ToInt32(linha["Cod_User_Alt"]);
                categoriaMeta.DtAltMeta = Convert.ToDateTime(linha["Data_Alt"]);
                categoriaMetaC.Add(categoriaMeta);
            }
            return categoriaMetaC;
        }

        public bool ConsultaMeta(Categoria_Meta categoriaMeta)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" select * from categoria_meta where Id_Meta = " + categoriaMeta.IdMeta);

                if (categoriaMeta.CodEmpr > 0)
                {
                    strSql.Append(" AND Cod_Empr = " + categoriaMeta.CodEmpr);
                }

                return cx.ExecutaValidacao(strSql.ToString());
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

        public bool ConsultaMetaCatMes(Categoria_Meta categoriaMeta)
        {
            DateTime convertMesMeta = categoriaMeta.DataMeta;
            var mesMeta = convertMesMeta.Month;
            var anoMeta = convertMesMeta.Year;
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();

            try
            {
                strSql.Append(" select * from categoria_meta where Cod_Cat = " + categoriaMeta.CodCat + " and month(Data_Ini_Meta) = " + mesMeta + "and year (Data_Ini_Meta) = " + anoMeta);
                if (categoriaMeta.CodEmpr > 0)
                {
                    strSql.Append(" AND Cod_Empr = " + categoriaMeta.CodEmpr);
                }
                return cx.ExecutaValidacao(strSql.ToString());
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



        public bool ConsultaLancamentoMeta(int codigo)
        {
            try
            {
                strSql.Append(" select * from pagamento where Id_Meta_Cat = " + codigo);
                return conexao.ExecutaValidacao(strSql.ToString());
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        public void ApagarMetaPagamento(int codigo)
        {
            strSql.Append(" UPDATE pagamento SET Id_Meta_Cat = null");
            strSql.Append(" WHERE Id_Meta_Cat = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }
        public string UltimaMetaCat(Categoria_Meta categoriaMeta)
        {
            strSql.Append(" SELECT max(Data_Ini_Meta) as resultado FROM categoria_meta ");
            strSql.Append(" WHERE cod_cat = " + categoriaMeta.CodCat);
            if (categoriaMeta.CodEmpr > 0)
            {
                strSql.Append(" AND Cod_Empr = " + categoriaMeta.CodEmpr);
            }

            return conexao.ExecutaDataReader(strSql.ToString(), "resultado");
        }
    }
}

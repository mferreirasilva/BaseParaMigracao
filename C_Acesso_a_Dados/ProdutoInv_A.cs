using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class ProdutoInv_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public ProdutoInv_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(ProdutoInv investimento)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodPrdInv", investimento.IdPrdInv);
            conexao.AdicionarParametros("PrdDesc", investimento.PrdDsc);
            conexao.AdicionarParametros("PrdTipo", investimento.PrdTipo);
            conexao.AdicionarParametros("PrdAtivo", investimento.Ativo);
            conexao.AdicionarParametros("CodUserLanc", investimento.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", investimento.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", investimento.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", investimento.DataAlt);
        }

        public void Inserir(ProdutoInv investimento)
        {
            strSql.Append(" INSERT INTO produto_investimento(Cod_Prd_Inv, Prd_Desc, Prd_Tipo, Prd_Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodPrdInv, @PrdDesc, @PrdTipo, @PrdAtivo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(investimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(ProdutoInv investimento)
        {
            strSql.Append(" UPDATE produto_investimento SET Prd_Desc = @PrdDesc, Prd_Tipo = @PrdTipo, Prd_Ativo = @PrdAtivo, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Prd_Inv = " + investimento.IdPrdInv);
            ParametrosIncluirAlterar(investimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM produto_investimento WHERE Cod_Prd_Inv =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public DataTable TipoInvestimento()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Tipo, Tip_Desc, Tip_Cat FROM tipo_investimento ORDER BY Tip_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public string CategoriaInv(int? codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT Tip_Cat FROM tipo_investimento WHERE Cod_Tipo =" + codigo);
                return cx.ExecutaDataReader(strSql.ToString(), "Tip_Cat");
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


        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Prd_Inv] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public ProdutoInv_C Pesquisa(int? codigo, string nome, int ativo)
        {
            strSql.Append(" SELECT * FROM produto_investimento prd left join tipo_investimento tip on prd.Prd_Tipo = tip.Cod_Tipo WHERE 1 = 1 ");       
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND Cod_Prd_Inv LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND Prd_Desc LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND Prd_Ativo = {0}", ativo);
            }
            strSql.Append(" ORDER BY Prd_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var investimento_C = new ProdutoInv_C();
            foreach (DataRow linha in dt.Rows)
            {
                var investimento = new ProdutoInv();
                investimento.IdPrdInv = Convert.ToInt32(linha["Cod_Prd_Inv"]);
                investimento.PrdDsc = Convert.ToString(linha["Prd_Desc"]);
                investimento.PrdTipo = Convert.ToInt32(linha["Prd_Tipo"]);
                investimento.PrdDescTipo = Convert.ToString(linha["Tip_Desc"]);
                investimento.CatInv = Convert.ToString(linha["Tip_Cat"]);
                investimento.Ativo = Convert.ToBoolean(linha["Prd_Ativo"]);
                investimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                investimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                investimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                investimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                investimento_C.Add(investimento);
            }
            return investimento_C;
        }
    }
}

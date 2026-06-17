using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Empresa_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Empresa_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(Empresa empresa)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("@CodEmpr", empresa.CodEmpr);
            conexao.AdicionarParametros("@DescEmpr", empresa.DescEmpr);
            conexao.AdicionarParametros("@AbrevEmpr", empresa.AbrevEmpr);
            conexao.AdicionarParametros("@Ativo", empresa.Ativo);
            conexao.AdicionarParametros("@CodUserLanc", empresa.CodUserLanc);
            conexao.AdicionarParametros("@DataLanc", empresa.DataLanc);
            conexao.AdicionarParametros("@CodUserAlt", empresa.CodUserAlt);
            conexao.AdicionarParametros("@DataAlt", empresa.DataAlt);
        }

        public void Inserir(Empresa empresa)
        {
            strSql.Append(" INSERT INTO empresa (Cod_Empr, Desc_Empr, Abrev_Empr, Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodEmpr, @DescEmpr, @AbrevEmpr, @Ativo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(empresa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Empresa empresa)
        {
            strSql.Append(" UPDATE empresa SET Desc_Empr = @DescEmpr, Abrev_Empr = @AbrevEmpr, Ativo = @Ativo, Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt");
            strSql.Append(" WHERE Cod_Empr =" + empresa.CodEmpr);
            ParametrosIncluirAlterar(empresa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE empresa WHERE Cod_Empr =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Cod_Empr] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public Empresa_C Pesquisa(int? codigo, string nome, int ativo)
        {
            strSql.Append(" select * from empresa empr WHERE 1 = 1 ");

            if (codigo > 0)
            {
                strSql.AppendFormat(" AND empr.Cod_Empr LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND empr.Desc_Empr LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND empr.Ativo = {0}", ativo);
            }
            strSql.Append(" Order BY empr.Desc_Empr");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var empresaC = new Empresa_C();
            foreach (DataRow linha in dt.Rows)
            {
                var empresa = new Empresa();
                empresa.CodEmpr = Convert.ToInt32(linha["Cod_Empr"]);
                empresa.DescEmpr = Convert.ToString(linha["Desc_Empr"]);
                empresa.AbrevEmpr = Convert.ToString(linha["Abrev_Empr"]);
                empresa.Ativo = Convert.ToBoolean(linha["Ativo"]);
                empresa.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                empresa.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                empresa.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                empresa.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                empresaC.Add(empresa);
            }
            return empresaC;
        }
    }
}

using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Despesa_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Despesa_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(Despesa despesa)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodDesp", despesa.IdDesp);
            conexao.AdicionarParametros("DescDesp", despesa.DescDesp);
            conexao.AdicionarParametros("CodCat", despesa.IdCategoria);
            conexao.AdicionarParametros("CodComp", despesa.IdComprador);
            conexao.AdicionarParametros("TipoDesp", despesa.TipoDesp);
            conexao.AdicionarParametros("Ativo", despesa.Ativo);
            conexao.AdicionarParametros("CodUserLanc", despesa.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", despesa.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", despesa.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", despesa.DataAlt);
        }

        public void Inserir(Despesa despesa)
        {
            strSql.Append(" INSERT INTO despesa(Cod_Desp, Desc_Desp, Cod_Cat, Cod_Comp, Cod_Tipo_Desp, Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodDesp, @DescDesp, @CodCat, @CodComp, @TipoDesp, @Ativo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(despesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Despesa despesa)
        {
            strSql.Append(" UPDATE despesa SET Desc_Desp = @DescDesp, Cod_Cat = @CodCat, Cod_Comp = @CodComp, Cod_Tipo_Desp = @TipoDesp, Ativo = @Ativo,");
            strSql.Append(" Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc, Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Desp = " + despesa.IdDesp);
            ParametrosIncluirAlterar(despesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM despesa WHERE Cod_Desp =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Despesa] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public Despesa_C Pesquisa(int? codigo, string nome, int? ativo)
        {
            strSql.Append(" SELECT desp.Cod_Desp, desp.Desc_Desp, desp.Cod_Cat, cat.Cat_Desp, desp.Cod_Comp, comp.Nom_Comp, desp.cod_tipo_desp, ");
            strSql.Append(" td.desc_tipo_desp, desp.Ativo, desp.Cod_User_Lanc, us.Login AS UserLanc, desp.Data_Lanc, desp.Cod_User_Alt, us.Login AS UserAlt,");
            strSql.Append(" desp.Data_Alt FROM despesa AS desp");
            strSql.Append(" JOIN categoria AS cat ON desp.Cod_Cat = cat.Cod_Cat");
            strSql.Append(" JOIN comprador as comp ON desp.Cod_Comp = comp.Cod_Comp");
            strSql.Append(" LEFT JOIN tipo_despesa as td ON desp.cod_tipo_desp = td.cod_tipo_desp");
            strSql.Append(" JOIN usuario AS us ON desp.Cod_User_Lanc = us.Cod_User");

            if (codigo > 0)
            {
                strSql.AppendFormat(" AND Cod_Desp LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND Desc_Desp LIKE '%{0}%'", nome);
   
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND desp.Ativo = {0}", ativo);
            }
            strSql.Append(" ORDER BY Desc_Desp ");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var despesa_C = new Despesa_C();
            foreach (DataRow linha in dt.Rows)
            {
                var despesa = new Despesa();
                despesa.IdDesp = Convert.ToInt32(linha["Cod_Desp"]);
                despesa.DescDesp = Convert.ToString(linha["Desc_Desp"]);
                despesa.IdCategoria = Convert.ToInt32(linha["Cod_Cat"]);
                despesa.DescCategoria = Convert.ToString(linha["Cat_Desp"]);
                despesa.IdComprador = Convert.ToInt32(linha["Cod_Comp"]);
                despesa.DescComprador = Convert.ToString(linha["Nom_Comp"]);
                despesa.TipoDesp = Convert.ToInt32(linha["Cod_Tipo_Desp"]);
                despesa.NomeTipoDesp = Convert.ToString(linha["Desc_Tipo_Desp"]);
                despesa.Ativo = Convert.ToBoolean(linha["Ativo"]);
                despesa.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                despesa.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                despesa.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                despesa.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                despesa_C.Add(despesa);
            }
            return despesa_C;
        }

        public DataTable CarregaCategoria()
        {
            strSql.Append(" SELECT Cod_Cat, Cat_Desp FROM categoria ORDER BY Cat_Desp");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable CarregaComprador()
        {
            strSql.Append(" SELECT Cod_Comp, Nom_Comp FROM comprador ORDER BY Nom_Comp");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable CarregaTipoDespesa()
        {
            strSql.Append(" SELECT Cod_Tipo_Desp, Desc_Tipo_Desp FROM tipo_despesa where ativo = 1 ORDER BY Desc_Tipo_Desp");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }
    }
}

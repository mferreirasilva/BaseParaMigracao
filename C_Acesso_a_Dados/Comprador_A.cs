using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Comprador_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Comprador_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(Comprador comprador)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodComp", comprador.IdComp);
            conexao.AdicionarParametros("NomComp", comprador.NomComp);
            conexao.AdicionarParametros("CodUserLanc", comprador.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", comprador.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", comprador.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", comprador.DataAlt);
        }

        public void Inserir(Comprador comprador)
        {
            strSql.Append(" INSERT INTO comprador(Cod_Comp, Nom_Comp, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodComp, @NomComp, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(comprador);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Comprador comprador)
        {
            strSql.Append(" UPDATE comprador SET Nom_Comp = @NomComp, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Comp = " + comprador.IdComp);
            ParametrosIncluirAlterar(comprador);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM comprador WHERE Cod_Comp =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Comprador] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public Comprador_C Pesquisa(int? codigo, string nome)
        {
            strSql.Append(" SELECT * FROM comprador WHERE 1 = 1");       
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND Cod_Comp LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND Nom_Comp LIKE '%{0}%'", nome);
            }            
            strSql.Append(" ORDER BY Nom_Comp");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var comprador_C = new Comprador_C();
            foreach (DataRow linha in dt.Rows)
            {
                var comprador = new Comprador();
                comprador.IdComp = Convert.ToInt32(linha["Cod_Comp"]);
                comprador.NomComp = Convert.ToString(linha["Nom_Comp"]);
                comprador.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                comprador.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                comprador.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                comprador.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                comprador_C.Add(comprador);
            }
            return comprador_C;
        }

        public DataSet RelComprador()
        {
            strSql.Append(" SELECT * FROM comprador ");
            strSql.Append(" ORDER BY Nom_Comp");
            DataSet ds = conexao.Preenche(strSql.ToString());
            return ds;
        }
    }
}

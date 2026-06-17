using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Corretora_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Corretora_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(Corretora corretora)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodCrt", corretora.IdCorretora);
            conexao.AdicionarParametros("CrtDesc", corretora.DesCorretora);
            conexao.AdicionarParametros("CrtBanco", corretora.Banco);
            conexao.AdicionarParametros("CrtAgencia", corretora.Agencia);
            conexao.AdicionarParametros("CrtConta", corretora.Conta);
            conexao.AdicionarParametros("CrtAtivo", corretora.Ativo);
            conexao.AdicionarParametros("CodUserLanc", corretora.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", corretora.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", corretora.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", corretora.DataAlt);
        }

        public void Inserir(Corretora corretora)
        {
            strSql.Append(" INSERT INTO corretora(Cod_Crt, Crt_Desc, Crt_Banco, Crt_Agencia, Crt_Conta, Crt_Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodCrt, @CrtDesc, @CrtBanco, @CrtAgencia, @CrtConta, @CrtAtivo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(corretora);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Corretora corretora)
        {
            strSql.Append(" UPDATE corretora SET Crt_Desc = @CrtDesc, Crt_Banco = @CrtBanco, Crt_Agencia = @CrtAgencia, Crt_Conta = @CrtConta, ");
            strSql.Append(" Crt_Ativo = @CrtAtivo, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Crt = " + corretora.IdCorretora);
            ParametrosIncluirAlterar(corretora);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM corretora WHERE Cod_Crt =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Corretora] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public Corretora_C Pesquisa(int? codigo, string nome)
        {
            strSql.Append(" SELECT crt.Cod_Crt, crt.Crt_Desc, crt.Crt_Banco, crt.Crt_Agencia, crt.Crt_Conta, crt.Crt_Ativo, ");
            strSql.Append(" crt.Cod_User_Lanc, crt.Data_Lanc, crt.Cod_User_Alt, crt.Data_Alt");
            strSql.Append(" FROM corretora crt WHERE 1 = 1 ");       
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND crt.Cod_Crt LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND crt.Crt_Desc LIKE '%{0}%'", nome);
            }            
            strSql.Append(" ORDER BY crt.Crt_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var corretora_C = new Corretora_C();
            foreach (DataRow linha in dt.Rows)
            {
                var corretora = new Corretora();
                corretora.IdCorretora = Convert.ToInt32(linha["Cod_Crt"]);
                corretora.DesCorretora = Convert.ToString(linha["Crt_Desc"]);
                corretora.Banco = Convert.ToString(linha["Crt_Banco"]);
                corretora.Agencia = Convert.ToString(linha["Crt_Agencia"]);
                corretora.Conta = Convert.ToString(linha["Crt_Conta"]);
                corretora.Ativo = Convert.ToBoolean(linha["Crt_Ativo"]);
                corretora.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                corretora.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                corretora.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                corretora.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                corretora_C.Add(corretora);
            }
            return corretora_C;
        }
    }
}

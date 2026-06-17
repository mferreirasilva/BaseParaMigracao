using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using C_Acesso_a_Dados.Properties;

namespace C_Acesso_a_Dados
{
    public class ConexaoDados
    {
        private String _stringConexao;
        private SqlConnection _conexao;
        private SqlTransaction _transaction;


        public ConexaoDados(String dadosConexao)
        {
            this._conexao = new SqlConnection();
            this.StringConexao = dadosConexao;
            this._conexao.ConnectionString = dadosConexao;
        }

        public String StringConexao
        {
            get { return this._stringConexao; }
            set { this._stringConexao = value; }
        }

        public SqlConnection ObjetoConexao
        {
            get { return this._conexao; }
            set { this._conexao = value; }
        }


        public SqlConnection CriarConexao()
        {
            return new SqlConnection(Settings.Default.StringConexao);
        }

        public SqlTransaction ObjetoTransacao
        {
            get { return this._transaction; }
            set { this._transaction = value; }
        }

        public void LimparParametros()
        {
            SqlParameterCollection.Clear();
        }

        private readonly SqlParameterCollection SqlParameterCollection = new SqlCommand().Parameters;

        public void AdicionarParametrosValue(string nomeParametro, object valorParametro)
        {
            SqlParameterCollection.AddWithValue(nomeParametro, valorParametro);
        }

        public void AdicionarParametros(string nomeParametro, object valorParametro)
        {
            SqlParameterCollection.Add(new SqlParameter(nomeParametro, valorParametro));
        }

        public string ExecutarComandosScalar(CommandType commandType, string procedureOuSQL)
        {
            string retorno;
            try
            {
                SqlCommand cmd = new SqlCommand();
                cmd = _conexao.CreateCommand();
                cmd.Connection = ObjetoConexao;
                cmd.Transaction = ObjetoTransacao;
                cmd.CommandType = commandType;
                cmd.CommandText = procedureOuSQL;
                cmd.CommandTimeout = 7200;//Valor em segundos
                foreach (SqlParameter SqlParameter in SqlParameterCollection)
                {
                    cmd.Parameters.AddWithValue(SqlParameter.ParameterName, SqlParameter.Value);
                }
                retorno = cmd.ExecuteScalar().ToString();
                return retorno;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro na execução do ExecuteScalar: " + ex.Message);
            }
        }

        public void ExecutarComandosNonQuery(string strSql)
        {
#pragma warning disable IDE0059 // Atribuição desnecessária de um valor
            SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0059 // Atribuição desnecessária de um valor
            cmd = _conexao.CreateCommand();
            cmd.Connection = ObjetoConexao;
            cmd.Transaction = ObjetoTransacao;
            cmd.CommandText = strSql;
            cmd.CommandTimeout = 7200;//Valor em segundos
            foreach (SqlParameter SqlParameter in SqlParameterCollection)
            {
                cmd.Parameters.AddWithValue(SqlParameter.ParameterName, SqlParameter.Value);
            }
            cmd.ExecuteNonQuery();
        }

        public SqlDataReader RetornaDataReader(string strQuery)
        {
#pragma warning disable IDE0017 // Simplificar a inicialização de objeto
            SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0017 // Simplificar a inicialização de objeto
            cmd.CommandText = strQuery;
            cmd.CommandType = CommandType.Text;
            cmd.Connection = ObjetoConexao;
            return cmd.ExecuteReader();
        }

        public string ExecutaDataReader(string strSql, string result)
        {
#pragma warning disable IDE0059 // Atribuição desnecessária de um valor
            SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0059 // Atribuição desnecessária de um valor
            cmd = _conexao.CreateCommand();
            cmd.Connection = ObjetoConexao;
            cmd.CommandText = strSql;
            cmd.CommandTimeout = 7200;//Valor em segundos
            string retorno;
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                retorno = dr[result].ToString();
                return retorno;
            }
            else
            {
#pragma warning disable IDE0059 // Atribuição desnecessária de um valor
                return retorno = (0).ToString();
#pragma warning restore IDE0059 // Atribuição desnecessária de um valor
            }
        }

#pragma warning disable IDE0060 // Remover o parâmetro não utilizado
        public string ExecutaVerificacao(string strSql, string result)
#pragma warning restore IDE0060 // Remover o parâmetro não utilizado
        {
#pragma warning disable IDE0059 // Atribuição desnecessária de um valor
            SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0059 // Atribuição desnecessária de um valor
            cmd = _conexao.CreateCommand();
            cmd.Connection = ObjetoConexao;
            cmd.CommandText = strSql;
            cmd.CommandTimeout = 7200;//Valor em segundos
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                dr.Read();
                return (1).ToString();
            }
            else
            {
                return (0).ToString();
            }
        }

        public bool ExecutaValidacao(string strSql)
        {
#pragma warning disable IDE0059 // Atribuição desnecessária de um valor
            SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0059 // Atribuição desnecessária de um valor
            cmd = _conexao.CreateCommand();
            cmd.Connection = ObjetoConexao;
            cmd.CommandText = strSql;
            cmd.CommandTimeout = 7200;//Valor em segundos
            var result = cmd.ExecuteScalar();

            if (result != null)
            {
                return true;
            }
            else
            {
                return false;
            }
          
        }

        public DataTable ExecutarConsultaDataTable(CommandType commandType, string procedureOuSQL)
        {
            Conectar();
#pragma warning disable IDE0059 // Atribuição desnecessária de um valor
            SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0059 // Atribuição desnecessária de um valor
            cmd = _conexao.CreateCommand();
            cmd.CommandType = commandType;
            cmd.CommandText = procedureOuSQL;
            cmd.CommandTimeout = 7200;
            foreach (SqlParameter SqlParameter in SqlParameterCollection)
            {
                cmd.Parameters.Add(new SqlParameter(SqlParameter.ParameterName, SqlParameter.Value));
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            Desconectar();
            return dt;
        }

        public DataSet Preenche(string comando)
        {
            try
            {
                Conectar();
#pragma warning disable IDE0017 // Simplificar a inicialização de objeto
                SqlCommand cmd = new SqlCommand();
#pragma warning restore IDE0017 // Simplificar a inicialização de objeto
                cmd.CommandText = comando;
                cmd.CommandType = CommandType.Text;
                cmd.Connection = ObjetoConexao;
                SqlDataAdapter da = new SqlDataAdapter();
                DataSet set = new DataSet();
                da.SelectCommand = cmd;
                da.Fill(set);
                return set;
            }
            catch (Exception erro)
            {
                throw new Exception("Erro ao executar os comandos de prechimento do servidor  \n" + erro.Message);
            }
            finally
            {
                Desconectar();
            }
        }

        public void Conectar()
        {
            this._conexao.Open();
        }

        public void Desconectar()
        {
            this._conexao.Close();
        }

        public void IniciarTransacao()
        {
            this._transaction = _conexao.BeginTransaction();
        }

        public void TerminarTransacao()
        {
            this._transaction.Commit();
        }

        public void CancelarTransacao()
        {
            this._transaction.Rollback();
        }


    }
}

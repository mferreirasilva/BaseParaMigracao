using System;
using System.Data;
using C_Acesso_a_Dados.Properties;
using System.Data.SqlClient;

namespace C_Acesso_a_Dados
{
    public class Acesso_BD
    {
        public SqlConnection CriarConexao()
        {
            return new SqlConnection(Settings.Default.StringConexao);
            //return new SqlConnection("SERVER=127.0.0.1; DATABASE=bd_mf;uid=root;Pwd=1234");
        }
      
        private SqlParameterCollection SqlParameterCollection = new SqlCommand().Parameters;

        public void LimparParametros()
        {
            SqlParameterCollection.Clear();
        }

        public void AdicionarParametros(string nomeParametro, object valorParametro)
        {
            SqlParameterCollection.Add(new SqlParameter(nomeParametro, valorParametro));
        }

        public void AdicionarParametrosValue(string nomeParametro, object valorParametro)
        {

            SqlParameterCollection.AddWithValue(nomeParametro, valorParametro);
        }

        //public object ExecutarComandos(CommandType commandType, string ProcedureOuSQL)
        //{
        //    try
        //    {
        //        SqlConnection con = CriarConexao();
        //        SqlCommand cmd = con.CreateCommand();
        //        cmd.Transaction = ObjetoTransacao;
        //        cmd.CommandType = commandType;
        //        cmd.CommandText = ProcedureOuSQL;
        //        cmd.CommandTimeout = 7200;//Valor em segundos
        //        foreach (SqlParameter SqlParameter in SqlParameterCollection)
        //        {
        //            cmd.Parameters.AddWithValue(SqlParameter.ParameterName, SqlParameter.Value);
        //        }
        //        return cmd.ExecuteScalar();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }

        //}

        public string ExecutarComandos(CommandType commandType, string ProcedureOuSQL)
        {
            SqlConnection con = CriarConexao();
            string retorno;

            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                //cmd.Transaction = ObjetoTransacao;
                cmd.CommandType = commandType;
                cmd.CommandText = ProcedureOuSQL;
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
                throw new Exception(ex.Message);
            }
            //con.Close();
        }

        public DataTable ExecutarConsulta(CommandType commandType, string procedureOuSQL)
        {
            try
            {
                SqlConnection con = CriarConexao();
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = commandType;
                cmd.CommandText = procedureOuSQL;
                cmd.CommandTimeout = 7200;

                foreach (SqlParameter SqlParameter in SqlParameterCollection)

                    cmd.Parameters.Add(new SqlParameter(SqlParameter.ParameterName, SqlParameter.Value));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}


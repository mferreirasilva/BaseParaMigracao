using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Acesso_a_Dados
{
    public class Login_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Login_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        //private void ParametrosConectar(Login login)
        //{
        //    conexao.LimparParametros();
        //    conexao.AdicionarParametros("@Login", login.Usuario);
        //    conexao.AdicionarParametros("@Senha", login.Senha);
        //}

        //public string Conectar(string usuario, string senha )
        //{
        //    strSql.Append(" SELECT Login FROM usuario WHERE Login ='" + usuario + "'" + "AND Senha = '" + senha + "'");
        //    return conexao.ExecutaVerificacao(strSql.ToString(), "Login");
        //}

        public List<Login> Conectar(string usuario, string senha)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            List<Login> loginList = new List<Login>();
            using (SqlConnection cx = new SqlConnection(DadosDaConexao.StringDaConexao))
            {
                cx.Open();

                string sql = string.Format("SELECT usr.Cod_User, usr.Login, usr.Cod_Empr, empr.Abrev_Empr, usr.Perfil FROM usuario usr left join empresa empr on usr.Cod_Empr = empr.Cod_Empr WHERE usr.Login = @usuario AND usr.Senha = @senha ");


                using (SqlCommand cmd = new SqlCommand(sql, cx))
                {
                    cmd.Parameters.Add(new SqlParameter("@usuario", usuario));
                    cmd.Parameters.Add(new SqlParameter("@senha", senha));

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        loginList.Add(new Login
                        {
                            CodUser = reader.GetInt32(0),
                            Usuario = reader.GetString(1),
                            CodEmpr = reader.GetInt32(2),
                            AbrevEmpr = reader.GetString(3),
                            CodPerfil = reader.GetInt32(4)
                        });

                        return loginList;
                    }
                }
                cx.Close();
            }
            return loginList;
        }

    }
}

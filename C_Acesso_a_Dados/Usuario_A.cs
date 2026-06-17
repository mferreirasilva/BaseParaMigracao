using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Objeto_Transferencia;
using System.Data;

namespace C_Acesso_a_Dados
{
    public class Usuario_A
    {
        private ConexaoDados conexao;
        int tipoMovimento = 0;
        StringBuilder strSql = new StringBuilder();

        public Usuario_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosInserirAlterar(Usuario usuario)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("@CodUser", usuario.IdUser);
            conexao.AdicionarParametros("@Nome", usuario.NomeUser);

            if (!String.IsNullOrEmpty(usuario.SenhaUser))
            {
                conexao.AdicionarParametros("@Senha", usuario.SenhaUser);
            }
            if (tipoMovimento == 0)
            {
                conexao.AdicionarParametros("@Login", usuario.LoginUser);
                conexao.AdicionarParametros("@CodUserLanc", usuario.User_Lanc);
                conexao.AdicionarParametros("@DataLanc", usuario.Dt_Lanc);
            }
            conexao.AdicionarParametros("@Perfil", usuario.CodPerfil);
            conexao.AdicionarParametros("@CodEmpr", usuario.CodEmpr);
            conexao.AdicionarParametros("@StatusUser", usuario.StatusUser);
            conexao.AdicionarParametros("@ResetSenha", usuario.ResetUser);
            conexao.AdicionarParametros("@CodUserAlt", usuario.User_Alt);
            conexao.AdicionarParametros("@DataAlt", usuario.Dt_Alt);
        }

        public void Inserir(Usuario usuario)
        {
            strSql.Append(" INSERT INTO usuario (Cod_User, Nome, Login, Senha, Perfil, Cod_Empr, Status_User, Reset_Senha,");
            strSql.Append(" Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt)");
            strSql.Append(" VALUES (@CodUser, @Nome, @Login, @Senha, @Perfil, @CodEmpr, @StatusUser, @ResetSenha, @CodUserLanc,");
            tipoMovimento = 0;
            strSql.Append(" @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosInserirAlterar(usuario);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Usuario usuario)
        {
            strSql.Append(" UPDATE usuario SET Nome = @Nome, Perfil = @Perfil, Cod_Empr = @CodEmpr, Status_User = @StatusUser,");
            if (!String.IsNullOrEmpty(usuario.SenhaUser))
            {
                strSql.Append(" Senha = @Senha, ");
            }
            strSql.Append(" Reset_Senha = @ResetSenha, Cod_User_Alt = @CodUserAlt,");
            strSql.Append(" Data_Alt = @DataAlt WHERE Cod_User =" + usuario.IdUser);
            tipoMovimento = 1;
            ParametrosInserirAlterar(usuario);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM usuario WHERE Cod_User = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Usuario] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public string VerificarExistente(string nome)
        {
            strSql.Append(" SELECT Login FROM usuario WHERE Login ='" + nome + "'");
            return conexao.ExecutaVerificacao(strSql.ToString(), "Login");
        }

        public Usuario_C Pesquisa(int? codigo, string nome)
        {
            strSql.Append(" SELECT usr.Cod_User, usr.Nome, usr.Login, usr.Senha, usr.Perfil, usr.Cod_Empr, empr.Abrev_Empr, ");
            strSql.Append(" usr.Status_User, usr.Reset_Senha,");
            strSql.Append(" usr.Cod_User_Lanc, usr.Data_Lanc, usr.Cod_User_Alt, usr.Data_Alt ");
            strSql.Append(" FROM usuario usr Left Join empresa empr on usr.Cod_Empr = empr.Cod_Empr ");
            strSql.Append(" WHERE 1 = 1");
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND usr.Cod_User LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND usr.Nome LIKE '%{0}%'", nome);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" OR usr.Login LIKE '%{0}%'", nome);
            }
            strSql.Append(" ORDER BY usr.Nome");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var lista = new Usuario_C();
            foreach (DataRow linha in dt.Rows)
            {
                var usuario = new Usuario();
                usuario.IdUser = Convert.ToInt32(linha["Cod_User"]);
                usuario.NomeUser = Convert.ToString(linha["Nome"]);
                usuario.LoginUser = Convert.ToString(linha["Login"]);
                usuario.SenhaUser = Convert.ToString(linha["Senha"]);
                usuario.CodPerfil = Convert.ToInt32(linha["Perfil"]);
                switch (usuario.CodPerfil)
                {
                    case 0:
                        usuario.Perfil = "Padrão";
                        break;
                    case 1:
                        usuario.Perfil = "Administrador";
                        break;
                    case 2:
                        usuario.Perfil = "Master";
                        break;

                    default:
                        usuario.Perfil = "Padrão";
                        break;
                }
                usuario.AbrevEmpr = Convert.ToString(linha["Abrev_Empr"]);
                usuario.StatusUser = Convert.ToBoolean(linha["Status_User"]);
                usuario.ResetUser = Convert.ToBoolean(linha["Reset_Senha"]);
                usuario.User_Lanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                usuario.Dt_Lanc = Convert.ToDateTime(linha["Data_Lanc"]);
                usuario.User_Alt = Convert.ToInt32(linha["Cod_User_Alt"]);
                usuario.Dt_Alt = Convert.ToDateTime(linha["Data_Alt"]);
                usuario.CodEmpr = Convert.ToInt32(linha["Cod_Empr"]);

   //             int? codEmprNull = (linha["Cod_Empr"] == null) ? (int?)0
   //: (int?)linha["Cod_Empr"];

   //             if (codEmprNull > 0)
   //             {
   //                 usuario.CodEmpr = Convert.ToInt32(linha["Cod_Empr"]);
   //             }


                lista.Add(usuario);
            }
            return lista;
        }

        public DataTable CarregaEmpresa()
        {
            strSql.Append(" SELECT Cod_Empr, Abrev_Empr FROM empresa ORDER BY Abrev_Empr");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }
    }
}

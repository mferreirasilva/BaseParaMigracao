using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;

namespace C_Negocios
{
    public class Login_N
    {
        /*
            private ConexaoDados conexao;


            public Login_N(ConexaoDados)
            {
                 this.conexao = cx;
            }

        */

        //public string Conectar(string usuario, string senha)
        //{
        //    var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
        //    cx.Conectar();
        //    try
        //    {
        //        return new Login_A(cx).Conectar(usuario, senha);
        //    }
        //    catch (Exception)
        //    {
        //        throw new Exception();
        //    }
        //    finally
        //    {
        //        cx.Desconectar();
        //    }
        //}

        public List<Login> Conectar(string usuario, string senha)
        {
            try
            {
                return new Login_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Conectar(usuario, senha);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

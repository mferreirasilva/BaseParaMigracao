using System;
using C_Acesso_a_Dados.Properties;
using System.Data.SqlClient;

namespace C_Acesso_a_Dados
{
    public class DadosDaConexao
    {
        public static string servidor;// BELEZAVIP-PC 
        public static string banco;// MF_Control ou BD_TESTE
        public static string usuario;// sa
        public static string senha;// sa102030

        public static String StringDaConexao
        {
            get
            {
                return @"Data Source=" + servidor + ";Initial Catalog=" + banco + ";User ID=" + usuario + ";Password=" + senha;
            }
        }

        //public static String StringDaConexao
        //{
        //    get
        //    {
        // // return "Data Source=MFERREIRA\\MF;Initial Catalog=MF_Control;Persist Security Info=True;User ID=sa;Password=123";

        //      // return "Data Source=MFERREIRA\\MF;Initial Catalog=bd_mf;Persist Security Info=True;User ID=sa;Password=123";

        //       return Settings.Default.StringConexao;
        //    }
    }
}

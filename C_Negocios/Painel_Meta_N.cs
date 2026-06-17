using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;

namespace C_Negocios
{
    public class Painel_Meta_N
    {
        private ConexaoDados conexao;

        public Painel_Meta_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public Painel_Meta_C CarregaDadosPainelMeta(Painel_Meta painelMeta)
        {
            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            Painel_Meta_A painelMeta_A = new Painel_Meta_A(cx);
            try
            {
                return painelMeta_A.CarregaDadosPainelMeta(painelMeta);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string BuscaValorMeta(int codigo)
        {
            return new Painel_Meta_A(conexao).BuscaValorMeta(codigo);
        }
    }
}

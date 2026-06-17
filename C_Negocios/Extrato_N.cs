using C_Acesso_a_Dados;
using C_Modelo;

namespace C_Negocios
{
    public class Extrato_N
    {
        private ConexaoDados conexao;

        public Extrato_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public Extrato_L CarregaExtrato()
        {
            return new Extrato_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaExtrato();
        }
    }
}

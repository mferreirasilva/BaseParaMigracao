using System;
using C_Acesso_a_Dados;
using C_Modelo;
using System.Data;

namespace C_Negocios
{

    public class Recebimento_N
    {
        private ConexaoDados conexao;
        public Recebimento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }


        public void Inserir(Recebimento_M recebimento_M)
        {
                new Recebimento_A(conexao).Inserir(recebimento_M);          
        }

        public void Alterar(Recebimento_M recebimento_M)
        {
                new Recebimento_A(conexao).Alterar(recebimento_M);       
        }

        public void Excluir(int codigo)
        {
                new Recebimento_A(conexao).Excluir(codigo);           
        }

        public int NewID()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return new Recebimento_A(cx).SequenceID();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                cx.Desconectar();
            }
        }
    }
}

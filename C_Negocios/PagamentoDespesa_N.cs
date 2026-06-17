using System;
using System.Collections.Generic;
using System.Data;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;

namespace C_Negocios
{
    public class PagamentoDespesa_N
    {
        private ConexaoDados conexao;
  
        public PagamentoDespesa_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(LancamentoDespesa lancamentoDespesa)
        {
            new PagamentoDespesa_A(conexao).Inserir(lancamentoDespesa);          
        }

        public void Alterar(LancamentoDespesa lancamentoDespesa)
        {
            new PagamentoDespesa_A(conexao).Alterar(lancamentoDespesa);
        }

        public void ExcluirPagto(int codigo)
        {
            new PagamentoDespesa_A(conexao).Excluir(codigo);
        }

        public void ExcluirTodosPagto(int codigo)
        {
            new PagamentoDespesa_A(conexao).ExcluirTodosPagto(codigo);
        }

        public int ContRecorNaoPaga(int codigo)
        {
            return new PagamentoDespesa_A(conexao).ContRecorNaoPagas(codigo);
        }

        public List<LancamentoDespesa> LancamentosNaoPagos(int codigo)
        {
            try
            {
                return new PagamentoDespesa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).LancamentosNaoPagos(codigo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ExcluirTodosNaoPago(int codigo)
        {
            new PagamentoDespesa_A(conexao).ExcluirTodosNaoPagos(codigo);
        }

        public int SequenceIdPgto()
        {
            return new PagamentoDespesa_A(conexao).SequenceIdPgto();
        }

        public int SequenceParc()
        {
            return new PagamentoDespesa_A(conexao).SequenceIdParc();
        }

        public LancamentoDespesa_C CarregaDadosPainelDespesa(PainelDespesa painelDespesa)
        {
            ConexaoDados cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            PagamentoDespesa_A pagamentoDespesa_A = new PagamentoDespesa_A(cx);
            try
            {
                return pagamentoDespesa_A.CarregaDadosPainelDespesa(painelDespesa);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


    }
}

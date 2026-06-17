using System;
using System.Data;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
namespace C_Negocios
{
    public class LancamentoDespesa_N
    {
        private ConexaoDados conexao;

        public LancamentoDespesa_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(LancamentoDespesa lancamentoDespesa)
        {
            new LancamentoDespesa_A(conexao).Inserir(lancamentoDespesa);
        }

        public void Alterar(LancamentoDespesa lancamentoDespesa)
        {
            new LancamentoDespesa_A(conexao).Alterar(lancamentoDespesa);
        }

        public void Excluir(int codigo)
        {
            new LancamentoDespesa_A(conexao).Excluir(codigo);
        }

        public void ExcluirTodos(int codigo, int tipo, string lancamentos)
        {
            new LancamentoDespesa_A(conexao).ExcluirTodasRecor(codigo, tipo, lancamentos);
        }

        public void ExclusaoRecor(int codigo)
        {
            new LancamentoDespesa_A(conexao).RecorExclusao(codigo);
        }

        public int NewID()
        {
            return new LancamentoDespesa_A(conexao).SequenceIdLanc();
        }

        public int SequenceRecor()
        {
            return new LancamentoDespesa_A(conexao).SequenceRecor();
        }

        public int SequenceLancPagto()
        {
            return new LancamentoDespesa_A(conexao).SequenceLancPagto();
        }

        public int ContRecor(int codigo)
        {
            return new LancamentoDespesa_A(conexao).ContRecor(codigo);
        }

        public DataTable CarregaComprador()
        {
            return new LancamentoDespesa_A(conexao).Comprador();
        }

        public DataTable CarregaFormaPagamento()
        {
            return new LancamentoDespesa_A(conexao).FormaPagamento();
        }

        public int ValidaMetaCat (int codigo)
        {
            return new LancamentoDespesa_A(conexao).ValidaMetaCat(codigo);
        }
    }
}


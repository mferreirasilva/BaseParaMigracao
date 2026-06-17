using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;

namespace C_Negocios
{
    public class TipoInvestimento_N
    {
        private ConexaoDados conexao;

        public TipoInvestimento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(TipoInvestimento tipoInvestimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new TipoInvestimento_A(cx).Inserir(tipoInvestimento);
                cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                cx.CancelarTransacao();
                throw new Exception(ex.Message);
            }
            finally
            {
                cx.Desconectar();
            }
        }

        public void Alterar(TipoInvestimento tipoInvestimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new TipoInvestimento_A(cx).Alterar(tipoInvestimento);
                cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                cx.CancelarTransacao();
                throw new Exception(ex.Message);
            }
            finally
            {
                cx.Desconectar();
            }
        }

        public void Excluir(TipoInvestimento tipoInvestimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new TipoInvestimento_A(cx).Excluir(tipoInvestimento.IdTipInv);
                cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                cx.CancelarTransacao();
                throw new Exception(ex.Message);
            }
            finally
            {
                cx.Desconectar();
            }
        }

        public int NewID()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new TipoInvestimento_A(cx).SequenceID());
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

        public TipoInvestimento_C CarregaDados(int? IdTipInv, string descricao, int ativo)
        {
            try
            {
                return new TipoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(IdTipInv, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}


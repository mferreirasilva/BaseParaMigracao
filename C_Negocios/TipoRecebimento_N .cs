using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;

namespace C_Negocios
{
    public class TipoRecebimento_N
    {
#pragma warning disable IDE0044 // Adicionar modificador somente leitura
#pragma warning disable IDE0052 // Remover membros particulares não lidos
        private ConexaoDados conexao;
#pragma warning restore IDE0052 // Remover membros particulares não lidos
#pragma warning restore IDE0044 // Adicionar modificador somente leitura

        public TipoRecebimento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(TipoRecebimento tipoRecebimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new TipoRecebimento_A(cx).Inserir(tipoRecebimento);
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

        public void Alterar(TipoRecebimento tipoRecebimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new TipoRecebimento_A(cx).Alterar(tipoRecebimento);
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

        public void Excluir(int id)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new TipoRecebimento_A(cx).Excluir(id);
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
                return Convert.ToInt32(new TipoRecebimento_A(cx).SequenceID());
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

        public TipoRecebimento_C CarregaDados(int? IdTipRec, string descricao, int ativo)
        {
            try
            {
                return new TipoRecebimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(IdTipRec, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}


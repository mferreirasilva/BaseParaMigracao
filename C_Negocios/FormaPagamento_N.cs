using C_Acesso_a_Dados;
using C_Modelo;
using System;

namespace C_Negocios
{
    public class FormaPagamento_N
    {
        private ConexaoDados conexao;

        public FormaPagamento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(FormaPagamento_M formaPagamento_M)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new FormaPagamento_A(cx).Inserir(formaPagamento_M);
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

        public void Alterar(FormaPagamento_M formaPagamento_M)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
            new FormaPagamento_A(cx).Alterar(formaPagamento_M);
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

        public void Excluir(FormaPagamento_M formaPagamento_M)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
            new FormaPagamento_A(cx).Excluir(formaPagamento_M.CodPagto);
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
            return new FormaPagamento_A(cx).SequenceID();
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

        public FormaPagmento_L CarregaDados(int? codigo, string descricao, int ativo)
        {
            try
            {
                return new FormaPagamento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string VerificarNomePagto(string nome)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
            return new FormaPagamento_A(cx).VerificarExistente(nome);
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

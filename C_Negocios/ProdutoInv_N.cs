using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;
using System.Data;

namespace C_Negocios
{
    public class ProdutoInv_N
    {
        private ConexaoDados conexao;

        public ProdutoInv_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(ProdutoInv investimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new ProdutoInv_A(cx).Inserir(investimento);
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

        public void Alterar(ProdutoInv investimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new ProdutoInv_A(cx).Alterar(investimento);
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

        public void Excluir(ProdutoInv investimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new ProdutoInv_A(cx).Excluir(investimento.IdPrdInv);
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

        public DataTable CarregaTipoInvestimento()
        {
            try
            {
                return new ProdutoInv_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).TipoInvestimento();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public int NewID()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new ProdutoInv_A(cx).SequenceID());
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

        public string CategoriaInv(int? codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToString(new ProdutoInv_A(conexao).CategoriaInv(codigo));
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


        public ProdutoInv_C CarregaDados(int? IdTipInv, string descricao, int ativo)
        {
            try
            {
                return new ProdutoInv_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(IdTipInv, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}


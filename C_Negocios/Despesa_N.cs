using System;
using System.Data;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;

namespace C_Negocios
{
    public class Despesa_N
    {
        private ConexaoDados conexao;

        public Despesa_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Despesa despesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Despesa_A(cx).Inserir(despesa);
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

        public void Alterar(Despesa despesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Despesa_A(cx).Alterar(despesa);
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

        public void Excluir(Despesa despesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Despesa_A(cx).Excluir(despesa.IdDesp);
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
                return Convert.ToInt32(new Despesa_A(cx).SequenceID());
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

        public Despesa_C CarregaDados(int? codigo, string descricao, int? ativo)
        {
            try
            {
                return new Despesa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao,ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaCategoria()
        {
            try
            {
                return new Despesa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaCategoria();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaComprador()
        {
            try
            {
                return new Despesa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaComprador();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaTipoDespesa()
        {
            try
            {
                return new Despesa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaTipoDespesa();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

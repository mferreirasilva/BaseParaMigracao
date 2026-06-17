using System;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;

namespace C_Negocios
{
    public class Tipo_Despesa_N
    {
        private ConexaoDados conexao;

        public Tipo_Despesa_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Tipo_Despesa tipoDespesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Tipo_Despesa_A(cx).Inserir(tipoDespesa);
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

        public void Alterar(Tipo_Despesa tipoDespesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Tipo_Despesa_A(cx).Alterar(tipoDespesa);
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

        public void Excluir(Tipo_Despesa tipoDespesa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Tipo_Despesa_A(cx).Excluir(tipoDespesa.IdTipoDesp);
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
                return Convert.ToInt32(new Tipo_Despesa_A(cx).SequenceID());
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

        public Tipo_Despesa_C CarregaDados(int? codigo, string descricao, int? ativo)
        {
            try
            {
                return new Tipo_Despesa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public double PercentualTipoDesp()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToDouble(new Tipo_Despesa_A(cx).PercentualTipoDesp());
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

        public Painel_Tipo_Desp_C CarregaTipoDespMes(Painel_Tipo_Desp painelTipoDesp)
        {
            try
            {
                return new Painel_Tipo_Desp_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaTipoDespMes(painelTipoDesp);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

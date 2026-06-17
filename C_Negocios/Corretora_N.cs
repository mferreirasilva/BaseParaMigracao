using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;
using System.Data;

namespace C_Negocios
{
    public class Corretora_N
    {

        private ConexaoDados conexao;

        public Corretora_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Corretora corretora)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Corretora_A(cx).Inserir(corretora);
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

        public void Alterar(Corretora corretora)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Corretora_A(cx).Alterar(corretora);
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

        public void Excluir(Corretora corretora)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Corretora_A(cx).Excluir(corretora.IdCorretora);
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
                return Convert.ToInt32(new Corretora_A(cx).SequenceID());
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

        public Corretora_C CarregaDados(int? IdCrt, string descricao)
        {
            try
            {
                return new Corretora_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(IdCrt, descricao);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public DataSet RelComprador()
        {
            try
            {
                return new Comprador_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).RelComprador();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

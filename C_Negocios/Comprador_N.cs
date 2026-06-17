using System;
using System.Data;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;


namespace C_Negocios
{
    public class Comprador_N
    {
        private ConexaoDados conexao;

        public Comprador_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Comprador comprador)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Comprador_A(cx).Inserir(comprador);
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

        public void Alterar(Comprador comprador)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Comprador_A(cx).Alterar(comprador);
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

        public void Excluir(Comprador comprador)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Comprador_A(cx).Excluir(comprador.IdComp);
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
                return Convert.ToInt32(new Comprador_A(cx).SequenceID());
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

        public Comprador_C CarregaDados(int? IdComp, string descricao)
        {
            try
            {
                return new Comprador_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(IdComp, descricao);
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

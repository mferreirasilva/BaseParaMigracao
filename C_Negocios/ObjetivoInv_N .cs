using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;

namespace C_Negocios
{
    public class ObjetivoInv_N
    {
        private ConexaoDados conexao;

        public ObjetivoInv_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(ObjetivoInv objetivoInv)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new ObjetivoInv_A(cx).Inserir(objetivoInv);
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

        public void Alterar(ObjetivoInv objetivoInv)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new ObjetivoInv_A(cx).Alterar(objetivoInv);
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

        public void Excluir(ObjetivoInv objetivoInv)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new ObjetivoInv_A(cx).Excluir(objetivoInv.IdObjInv);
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
                return Convert.ToInt32(new ObjetivoInv_A(cx).SequenceID());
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

        public ObjetivoInv_C CarregaDados(int? Id, string descricao, int ativo, int codEmpr)
        {
            try
            {
                return new ObjetivoInv_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(Id, descricao, ativo, codEmpr);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}


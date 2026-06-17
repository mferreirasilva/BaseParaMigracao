using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System.Data;


namespace C_Negocios
{
    public class OrigemRendimento_N
    {
        public ConexaoDados conexao;

        public OrigemRendimento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(OrigemRendimento origemRendimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new OrigemRendimento_A(cx).Inserir(origemRendimento);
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

        public void Alterar(OrigemRendimento origemRendimento)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new OrigemRendimento_A(cx).Alterar(origemRendimento);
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

        public void Excluir(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new OrigemRendimento_A(cx).Excluir(codigo);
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
            return new OrigemRendimento_A(cx).SequenceIdOriRend();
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

        public OrigemRendimento_C CarregaDados(int? codigo, string descricao)
        {
            try
            {
                return new OrigemRendimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaBeneficiario()
        {
            try
            {
                return new OrigemRendimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Beneficiario();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

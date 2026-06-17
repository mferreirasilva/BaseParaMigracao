using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Negocios
{
    public class Empresa_N
    {
        private ConexaoDados conexao;

        public Empresa_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Empresa empresa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Empresa_A(cx).Inserir(empresa);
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

        public void Alterar(Empresa empresa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Empresa_A(cx).Alterar(empresa);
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

        public void Excluir(Empresa empresa)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Empresa_A(cx).Excluir(empresa.CodEmpr);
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
                return Convert.ToInt32(new Empresa_A(cx).SequenceID());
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

        public Empresa_C CarregaDados(int? codigo, string descricao, int ativo)
        {
            try
            {
                return new Empresa_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

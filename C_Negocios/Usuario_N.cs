using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using C_Acesso_a_Dados;
using C_Objeto_Transferencia;



namespace C_Negocios
{
    public class Usuario_N
    {
        private ConexaoDados conexao;

        public Usuario_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Usuario usuario)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Usuario_A(cx).Inserir(usuario);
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

        public void Alterar(Usuario usuario)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Usuario_A(cx).Alterar(usuario);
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

        public void Excluir(Usuario usuario)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                new Usuario_A(cx).Excluir(usuario.IdUser);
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

        public Usuario_C CarregaDados(int? codigo, string descricao)
        {
            try
            {
                return new Usuario_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao);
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
                return new Usuario_A(cx).SequenceID();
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

        public string VerificaLogin(string nome)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return new Usuario_A(cx).VerificarExistente(nome);
            }
            catch (Exception)
            {
                throw new Exception();
            }
            finally
            {
                cx.Desconectar();
            }
        }

        public DataTable CarregaEmpresa()
        {
            try
            {
                return new Usuario_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaEmpresa();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

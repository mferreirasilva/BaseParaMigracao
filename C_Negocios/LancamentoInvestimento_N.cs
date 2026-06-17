using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;
using System.Data;

namespace C_Negocios
{
    public class LancamentoInvestimento_N
    {
        private ConexaoDados conexao;

        public LancamentoInvestimento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        #region ############ Lançamentos  #############

        public void Inserir(LancamentoInvestimento lancamentoInvestimento)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            //cx.Conectar();
            //cx.IniciarTransacao();
            try
            {
                new LancamentoInvestimento_A(conexao).Inserir(lancamentoInvestimento);
                //cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                //cx.CancelarTransacao();
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    cx.Desconectar();
            //}
        }

        public void Alterar(LancamentoInvestimento lancamentoInvestimento)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            //cx.Conectar();
            //cx.IniciarTransacao();
            try
            {
                new LancamentoInvestimento_A(conexao).Alterar(lancamentoInvestimento);
                //cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                //cx.CancelarTransacao();
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    cx.Desconectar();
            //}
        }

        public void Excluir(int codigo)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            //cx.Conectar();
            //cx.IniciarTransacao();
            try
            {
                new LancamentoInvestimento_A(conexao).Excluir(codigo);
                //cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                //cx.CancelarTransacao();
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    cx.Desconectar();
            //}
        }

        public void ExcluirTodos(int codigo)
        {
            new LancamentoInvestimento_A(conexao).ExcluirTodasRecor(codigo);
        }

        public void ExclusaoRecor(int codigo)
        {
            new LancamentoInvestimento_A(conexao).RecorExclusao(codigo);
        }
        public int ContRecor(int codigo)
        {
            return new LancamentoInvestimento_A(conexao).ContRecor(codigo);
        }

        public DataTable ObjetivoInv()
        {
            try
            {
                return new LancamentoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).ObjetivoInv();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable Corretora()
        {
            try
            {
                return new LancamentoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Corretora();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable ProdutoInv()
        {
            try
            {
                return new LancamentoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).ProdutoInv();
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
                return Convert.ToInt32(new LancamentoInvestimento_A(cx).SequenceID());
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

        public int NewIdRecor()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new LancamentoInvestimento_A(cx).SequenceIDRecLancInv());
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
        public LancamentoInvestimento_C CarregaDados(int? IdTipInv, string descricao, int ativo, int tipoPesquisa)
        {
            try
            {
                return new LancamentoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(IdTipInv, descricao, ativo, tipoPesquisa);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<LancamentoInvestimento> UltimoMvto(int codigo)
        {
            try
            {
                return new LancamentoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).UltimoMvto(codigo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region ############ Movimemento  #############
        public int NewIdMovto()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new LancamentoInvestimento_A(cx).SequenceIdMovto());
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

        public void InserirMovto(LancamentoInvestimento lancamentoInvestimento, int tipoChamada)
        {
            if (tipoChamada == 0)
            {
                var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
                cx.Conectar();
                cx.IniciarTransacao();

                try
                {
                    new LancamentoInvestimento_A(cx).InserirMovto(lancamentoInvestimento);
                    cx.TerminarTransacao();
                }
                catch (Exception ex)
                {
                    cx.CancelarTransacao();
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                new LancamentoInvestimento_A(conexao).InserirMovto(lancamentoInvestimento);
            }
        }

        public void AlterarMovto(LancamentoInvestimento lancamentoInvestimento, int tipoChamada)
        {
            if (tipoChamada == 0)
            {
                var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
                cx.Conectar();
                cx.IniciarTransacao();

                try
                {
                    new LancamentoInvestimento_A(cx).AlterarMovto(lancamentoInvestimento);
                    cx.TerminarTransacao();
                }
                catch (Exception ex)
                {
                    cx.CancelarTransacao();
                    throw new Exception(ex.Message);
                }
            }
            else
            {
                new LancamentoInvestimento_A(conexao).AlterarMovto(lancamentoInvestimento);
            }
        }

        public void ExcluirMovto(int codigo, int tipoChamada)
        {
            try
            {
                if (tipoChamada == 0)
                {
                    var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
                    cx.Conectar();
                    cx.IniciarTransacao();

                    try
                    {
                        new LancamentoInvestimento_A(cx).ExcluirMovto(codigo);
                        cx.TerminarTransacao();
                    }
                    catch (Exception ex)
                    {
                        cx.CancelarTransacao();
                        throw new Exception(ex.Message);
                    }
                }
                else
                {
                    new LancamentoInvestimento_A(conexao).ExcluirMovto(codigo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ExcluirTodosMovto(int codigo, int tipoChamada)
        {
            try
            {
                if (tipoChamada == 0)
                {
                    var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
                    cx.Conectar();
                    cx.IniciarTransacao();

                    try
                    {
                        new LancamentoInvestimento_A(cx).ExcluirTodosMovto(codigo);
                        cx.TerminarTransacao();
                    }
                    catch (Exception ex)
                    {
                        cx.CancelarTransacao();
                        throw new Exception(ex.Message);
                    }
                }
                else
                {
                    new LancamentoInvestimento_A(conexao).ExcluirTodosMovto(codigo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public int BuscaMovtoIni(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new LancamentoInvestimento_A(cx).BuscaMovtoIni(codigo));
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

        public LancamentoInvestimento_C CarregaDadosMovto(int codigo)
        {
            try
            {
                return new LancamentoInvestimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).PesquisaMovto(codigo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region ############ Aporte       #############

        public void InserirAporte(LancamentoInvestimento lancamentoInvestimento)
        {
            try
            {
                new LancamentoInvestimento_A(conexao).InserirAporte(lancamentoInvestimento);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void AlterarAporte(LancamentoInvestimento lancamentoInvestimento)
        {
            try
            {
                new LancamentoInvestimento_A(conexao).AlterarAporte(lancamentoInvestimento);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ExcluirAporte(int codigo)
        {
            try
            {
                try
                {
                    new LancamentoInvestimento_A(conexao).ExcluirAporte(codigo);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void ExcluirTodosAporte(int codigo)
        {
            try
            {
                new LancamentoInvestimento_A(conexao).ExcluirTodosAporte(codigo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public int NewIdAporte()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new LancamentoInvestimento_A(cx).SequenceIdAporte());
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
        public int BuscaAporteIni(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return Convert.ToInt32(new LancamentoInvestimento_A(cx).BuscaAporteIni(codigo));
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
        #endregion
    }

}

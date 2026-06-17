using C_Acesso_a_Dados;
using C_Objeto_Transferencia;
using System;

namespace C_Negocios
{
    public class Categoria_N
    {
        private ConexaoDados conexao;

        public Categoria_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void Inserir(Categoria_Meta categoriaMeta)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            //cx.Conectar();
            //cx.IniciarTransacao();
            Categoria_A categoriaA = new Categoria_A(conexao);
            try
            {
                if (categoriaMeta.ValorMeta >= 0 && categoriaMeta.DataMeta != Convert.ToDateTime("01/01/0001 00:00:00"))
                {
                    categoriaA.Inserir_Meta(categoriaMeta);
                }
                else
                {
                    categoriaA.Inserir(categoriaMeta);
                }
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

        public void Alterar(Categoria_Meta categoriaMeta)
        {
            //var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            Categoria_A categoriaA = new Categoria_A(conexao);
            //cx.Conectar();
            //cx.IniciarTransacao();
            try
            {
                if (categoriaMeta.ValorMeta >= 0 && categoriaMeta.DataMeta != Convert.ToDateTime("01/01/0001 00:00:00"))
                {
                    if (categoriaMeta.AlterarRecor == 0)
                    {
                        categoriaA.Alterar_Meta(categoriaMeta);
                    }
                    else
                    {
                        categoriaA.Alterar_Meta_Recor(categoriaMeta);
                    }
                }
                else
                {
                    categoriaA.Alterar(categoriaMeta);
                }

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

        public void Excluir(Categoria_Meta categoriaMeta)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            Categoria_A categoriaA = new Categoria_A(cx);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                if (categoriaMeta.IdMeta > 0)
                {
                    if (VerificaLancamentoMeta(categoriaMeta.IdMeta))
                    {
                        categoriaA.ApagarMetaPagamento(categoriaMeta.IdMeta);
                    }
                }
                categoriaA.Excluir(categoriaMeta.IdCat);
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

        public void ExcluirMeta(Categoria_Meta categoriaMeta)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            Categoria_A categoriaA = new Categoria_A(cx);
            cx.Conectar();
            cx.IniciarTransacao();
            try
            {
                if (categoriaMeta.IdMeta > 0)
                {
                    if (categoriaMeta.AlterarRecor == 0)
                    {
                        categoriaA.Excluir_Meta(categoriaMeta);
                    }
                    else
                    {
                        categoriaA.Excluir_Meta_Recor(categoriaMeta);
                    }

                }

                cx.TerminarTransacao();
            }
            catch (Exception ex)
            {
                //cx.CancelarTransacao();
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
                return new Categoria_A(cx).SequenceID();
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

        public int NewIdMeta()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return new Categoria_A(cx).SequenceIdMeta();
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
                return new Categoria_A(cx).SequenceIdRecor();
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

        public Categoria_Meta_C CarregaDados(int? codigo, string descricao, int ativo)
        {
            try
            {
                return new Categoria_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(codigo, descricao, ativo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Categoria_Meta_C CarregaDadosMeta(Categoria_Meta categoria_Meta)
        {
            try
            {
                return new Categoria_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).CarregaMeta(categoria_Meta);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool VerificaMeta(Categoria_Meta categoriaMeta)
        {
            return new Categoria_A(conexao).ConsultaMeta(categoriaMeta);
        }

        public bool VerificaMetaCatMes(Categoria_Meta categoriaMeta)
        {
            return new Categoria_A(conexao).ConsultaMetaCatMes(categoriaMeta);
        }

        public bool VerificaLancamentoMeta(int codigo)
        {
            return new Categoria_A(conexao).ConsultaLancamentoMeta(codigo);
        }


        public string UltimaMetaCat(Categoria_Meta categoriaMeta)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return new Categoria_A(cx).UltimaMetaCat(categoriaMeta);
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
    }
}

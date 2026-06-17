using System;
using System.Data;
using C_Objeto_Transferencia;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class LancamentoDespesa_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public LancamentoDespesa_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void ParametrosIncluirAlterar(LancamentoDespesa lancamentoDespesa)
        {
            conexao.AdicionarParametrosValue("@IdDesp", lancamentoDespesa.IdDesp);
            conexao.AdicionarParametrosValue("@DataDesp", lancamentoDespesa.DataDesp);
            conexao.AdicionarParametrosValue("@CodDesp", lancamentoDespesa.CodDesp);
            conexao.AdicionarParametrosValue("@CodCat", lancamentoDespesa.CodCat);
            conexao.AdicionarParametrosValue("@DetDesp", lancamentoDespesa.DetDesp);
            conexao.AdicionarParametrosValue("@CodComp", lancamentoDespesa.CodComp);
            conexao.AdicionarParametrosValue("@PagRecor", lancamentoDespesa.PagRecor);
            conexao.AdicionarParametrosValue("@QtdRecor", lancamentoDespesa.QtdRecor);
            conexao.AdicionarParametrosValue("@NumRecor", lancamentoDespesa.NumRecor);
            conexao.AdicionarParametrosValue("@SeqRecor", lancamentoDespesa.SeqRecor);
            conexao.AdicionarParametrosValue("@SeqLancPagto", lancamentoDespesa.SeqLancPagto);
            conexao.AdicionarParametrosValue("@CodUserLanc", lancamentoDespesa.CodUserLanc);
            conexao.AdicionarParametrosValue("@DataLanc", lancamentoDespesa.DataLanc);
            conexao.AdicionarParametrosValue("@CodUserAlt", lancamentoDespesa.CodUserAlt);
            conexao.AdicionarParametrosValue("@DataAlt", lancamentoDespesa.DataAlt);
        }

        public void Inserir(LancamentoDespesa lancamentoDespesa)
        {
            conexao.LimparParametros();
            strSql.Append(" INSERT INTO lancamento_despesa(ID_Desp, Data_Desp, Cod_Desp, Cod_Cat, Det_Desp, Cod_Comp, Pag_Recor, Qtd_Recor,");
            strSql.Append(" Num_Recor, Seq_Recor, Seq_Lanc_Pagto, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES (@IdDesp, @DataDesp, @CodDesp, @CodCat, @DetDesp, @CodComp, @PagRecor, @QtdRecor,");
            strSql.Append(" @NumRecor, @SeqRecor, @SeqLancPagto, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(lancamentoDespesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(LancamentoDespesa lancamentoDespesa)
        {
            conexao.LimparParametros();
            strSql.Append(" UPDATE lancamento_despesa SET Data_Desp = @DataDesp, Cod_Desp = @CodDesp, Cod_Cat = @CodCat, Det_Desp = @DetDesp,");
            strSql.Append(" Cod_Comp = @CodComp, Pag_Recor = @PagRecor, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc, Cod_User_Alt = @CodUserAlt,");
            strSql.Append(" Data_Alt = @DataAlt, Seq_Recor = @SeqRecor WHERE Id_Desp =" + lancamentoDespesa.IdDesp);
            ParametrosIncluirAlterar(lancamentoDespesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM lancamento_despesa WHERE Id_Desp =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void ExcluirTodasRecor(int codigo, int tipo, string lancamentos)
        {
            if (tipo == 0)
            {
                strSql.Append(" DELETE FROM lancamento_despesa WHERE Seq_Lanc_Pagto =" + codigo);
            }
            else
            {
                strSql.Append(" DELETE FROM lancamento_despesa WHERE ID_Desp IN (" + lancamentos + ")");
            }
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceIdLanc()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Lanc_Desp] as resultado");
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "resultado"));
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

        public int SequenceRecor()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Recor] as resultado");
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "resultado"));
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

        public int SequenceLancPagto()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Lanc_Pagto] as resultado");
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "resultado"));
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

        public int ContRecor(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT Count (Seq_Lanc_Pagto) as Agrup FROM lancamento_despesa WHERE Seq_Lanc_Pagto =" + codigo);
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "Agrup"));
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

        public string RecorExclusao(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" SELECT Id_Desp FROM lancamento_despesa WHERE Seq_Recor =" + codigo);
                return cx.ExecutaDataReader(strSql.ToString(), "Id_Desp");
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

        public DataTable Comprador()
        {
            strSql.Append(" SELECT Cod_Comp, Nom_Comp FROM Comprador ORDER BY Nom_Comp");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable FormaPagamento()
        {
            //strSql.Append(" SELECT Cod_Pagto, Nom_Pagto FROM Forma_Pagamento ORDER BY Nom_Pagto");
            strSql.Append(" SELECT Cod_Pagto, Concat(Cod_Pagto, ' - ', Nom_Pagto) as Nom_Pagto FROM Forma_Pagamento Where Ativo = 1 ORDER BY Nom_Pagto");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public int ValidaMetaCat(int codigo)
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                strSql.Append(" select Id_Meta from categoria_meta meta where meta.Data_Ini_Meta = (select max(m.Data_Ini_Meta) from categoria_meta m ");
                strSql.Append(" where m.Cod_Cat = " + codigo + ")");
                return Convert.ToInt32(cx.ExecutaDataReader(strSql.ToString(), "Id_Meta"));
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

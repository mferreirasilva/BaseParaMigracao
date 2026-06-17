using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Tipo_Despesa_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Tipo_Despesa_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }


        private void ParametrosIncluirAlterar(Tipo_Despesa tipoDespesa)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodTipoDesp", tipoDespesa.IdTipoDesp);
            conexao.AdicionarParametros("DescTipoDesp", tipoDespesa.DescTipoDesp);
            conexao.AdicionarParametros("PercTipoDesp", tipoDespesa.PercTipoDesp);
            conexao.AdicionarParametros("Ativo", tipoDespesa.Ativo);
            conexao.AdicionarParametros("CodUserLanc", tipoDespesa.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", tipoDespesa.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", tipoDespesa.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", tipoDespesa.DataAlt);
        }

        public void Inserir(Tipo_Despesa tipoDespesa)
        {
            strSql.Append(" INSERT INTO tipo_despesa(Cod_Tipo_Desp, Desc_Tipo_Desp, Ativo, Perc_Tipo_Desp, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodTipoDesp, @DescTipoDesp, @Ativo, @PercTipoDesp, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(tipoDespesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Tipo_Despesa tipoDespesa)
        {
            strSql.Append(" UPDATE tipo_despesa SET Desc_Tipo_Desp = @DescTipoDesp, Ativo = @Ativo, Perc_Tipo_Desp = @PercTipoDesp, ");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Tipo_Desp = " + tipoDespesa.IdTipoDesp);
            ParametrosIncluirAlterar(tipoDespesa);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM tipo_despesa WHERE Cod_Tipo_Desp = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Tipo_Despesa] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public Tipo_Despesa_C Pesquisa(int? codigo, string nome, int? ativo)
        {
            try
            {
                strSql.Append(" SELECT td.cod_tipo_desp, td.desc_tipo_desp, td.perc_tipo_desp, td.ativo, ");
                strSql.Append(" td.Cod_User_Lanc, userL.Login AS User_Lanc, td.Data_Lanc, td.Cod_User_Alt, userA.Login AS User_Alt, td.Data_Alt ");
                strSql.Append(" FROM tipo_despesa td ");
                strSql.Append(" INNER JOIN usuario userL ON td.Cod_User_Lanc = userL.Cod_User");
                strSql.Append(" INNER JOIN usuario userA ON td.Cod_User_Alt = userA.Cod_User");
                strSql.Append(" WHERE 1 = 1 ");
                if (codigo > 0)
                {
                    strSql.AppendFormat(" AND td.cod_tipo_desp LIKE '%{0}%'", codigo);
                }
                if (!string.IsNullOrEmpty(nome))
                {
                    strSql.AppendFormat(" AND td.desc_tipo_desp LIKE '%{0}%'", nome);

                }
                if (ativo == 1)
                {
                    strSql.AppendFormat(" AND td.Ativo = {0}", ativo);
                }
                strSql.Append(" ORDER BY td.desc_tipo_desp ");

                var dtb = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
                var reTipoDespesa_C = new Tipo_Despesa_C();
                foreach (DataRow linha in dtb.Rows)
                {
                    var tipoDespesa = new Tipo_Despesa();
                    tipoDespesa.IdTipoDesp = Convert.ToInt32(linha["Cod_Tipo_Desp"]);
                    tipoDespesa.DescTipoDesp = Convert.ToString(linha["Desc_Tipo_Desp"]);
                    tipoDespesa.PercTipoDesp = Convert.ToInt32(linha["Perc_Tipo_Desp"]);
                    tipoDespesa.Ativo = Convert.ToBoolean(linha["Ativo"]);
                    tipoDespesa.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                    tipoDespesa.UserLanc = Convert.ToString(linha["User_Lanc"]);
                    tipoDespesa.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                    tipoDespesa.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                    tipoDespesa.UserAlt = Convert.ToString(linha["User_Alt"]);
                    tipoDespesa.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                    reTipoDespesa_C.Add(tipoDespesa);
                }
                return reTipoDespesa_C;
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
                strSql.Append(" SELECT Sum (Perc_Tipo_Desp) as perc FROM tipo_despesa WHERE Ativo = 1 ");
                return Convert.ToDouble(cx.ExecutaDataReader(strSql.ToString(), "perc"));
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

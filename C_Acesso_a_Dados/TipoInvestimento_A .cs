using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class TipoInvestimento_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public TipoInvestimento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(TipoInvestimento tipoInvestimento)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodTipo", tipoInvestimento.IdTipInv);
            conexao.AdicionarParametros("TipDesc", tipoInvestimento.TipInvDsc);
            conexao.AdicionarParametros("TipCat", tipoInvestimento.TipInvCat);
            conexao.AdicionarParametros("TipAtivo", tipoInvestimento.Ativo);
            conexao.AdicionarParametros("CodUserLanc", tipoInvestimento.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", tipoInvestimento.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", tipoInvestimento.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", tipoInvestimento.DataAlt);
        }

        public void Inserir(TipoInvestimento tipoInvestimento)
        {
            strSql.Append(" INSERT INTO tipo_investimento(Cod_Tipo, Tip_Desc, Tip_Cat, Tip_Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodTipo, @TipDesc, @TipCat, @TipAtivo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(tipoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(TipoInvestimento tipoInvestimento)
        {
            strSql.Append(" UPDATE tipo_investimento SET Tip_Desc = @TipDesc, Tip_Cat = @TipCat, Tip_Ativo = @TipAtivo, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Tipo = " + tipoInvestimento.IdTipInv);
            ParametrosIncluirAlterar(tipoInvestimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM tipo_investimento WHERE Cod_Tipo =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Tipo_Inv] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public TipoInvestimento_C Pesquisa(int? codigo, string nome, int ativo)
        {
            strSql.Append(" SELECT * FROM tipo_investimento WHERE 1 = 1 ");       
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND Cod_Tipo LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND Tip_Desc LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND Tip_Ativo = {0}", ativo);
            }
            strSql.Append(" ORDER BY Tip_Desc");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var tipoInvestimento_C = new TipoInvestimento_C();
            foreach (DataRow linha in dt.Rows)
            {
                var tipoInvestimento = new TipoInvestimento();
                tipoInvestimento.IdTipInv = Convert.ToInt32(linha["Cod_Tipo"]);
                tipoInvestimento.TipInvDsc = Convert.ToString(linha["Tip_Desc"]);
                tipoInvestimento.TipInvCat = Convert.ToString(linha["Tip_Cat"]);
                tipoInvestimento.Ativo = Convert.ToBoolean(linha["Tip_Ativo"]);
                tipoInvestimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                tipoInvestimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                tipoInvestimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                tipoInvestimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                tipoInvestimento_C.Add(tipoInvestimento);
            }
            return tipoInvestimento_C;
        }
    }
}

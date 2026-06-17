using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Acesso_a_Dados
{
    public class TipoRecebimento_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public TipoRecebimento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(TipoRecebimento tipoRecebimento)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("CodTipo", tipoRecebimento.IdTipRec);
            conexao.AdicionarParametros("TipDesc", tipoRecebimento.TipRecDsc);
            conexao.AdicionarParametros("TipAtivo", tipoRecebimento.Ativo);
            conexao.AdicionarParametros("CodUserLanc", tipoRecebimento.CodUserLanc);
            conexao.AdicionarParametros("DataLanc", tipoRecebimento.DataLanc);
            conexao.AdicionarParametros("CodUserAlt", tipoRecebimento.CodUserAlt);
            conexao.AdicionarParametros("DataAlt", tipoRecebimento.DataAlt);
        }

        public void Inserir(TipoRecebimento tipoRecebimento)
        {
            strSql.Append(" INSERT INTO tipo_recebimento(Cod_Tipo_Rec, Desc_Tipo_Rec, Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES ( @CodTipo, @TipDesc, @TipAtivo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(tipoRecebimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(TipoRecebimento tipoRecebimento)
        {
            strSql.Append(" UPDATE tipo_recebimento SET Desc_Tipo_Rec = @TipDesc, Ativo = @TipAtivo, Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc,");
            strSql.Append(" Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Tipo_Rec = " + tipoRecebimento.IdTipRec);
            ParametrosIncluirAlterar(tipoRecebimento);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM tipo_recebimento WHERE Cod_Tipo_Rec =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Tipo_Rec] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public TipoRecebimento_C Pesquisa(int? codigo, string nome, int ativo)
        {
            strSql.Append(" SELECT * FROM tipo_recebimento WHERE 1 = 1 ");
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND (Cod_Tipo_Rec LIKE '%{0}%'", codigo);
                strSql.AppendFormat(" OR Desc_Tipo_Rec LIKE '%{0}%')", codigo);

            }
            if (!string.IsNullOrEmpty(nome) && codigo <= 0)
            {
                strSql.AppendFormat(" AND Desc_Tipo_Rec LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND Ativo = {0}", ativo);
            }
            strSql.Append(" ORDER BY Desc_Tipo_Rec");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var tipoRecebimento_C = new TipoRecebimento_C();
            foreach (DataRow linha in dt.Rows)
            {
#pragma warning disable IDE0017 // Simplificar a inicialização de objeto
                var tipoRecebimento = new TipoRecebimento();
#pragma warning restore IDE0017 // Simplificar a inicialização de objeto
                tipoRecebimento.IdTipRec = Convert.ToInt32(linha["Cod_Tipo_Rec"]);
                tipoRecebimento.TipRecDsc = Convert.ToString(linha["Desc_Tipo_Rec"]);
                tipoRecebimento.Ativo = Convert.ToBoolean(linha["Ativo"]);
                tipoRecebimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                tipoRecebimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                tipoRecebimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                tipoRecebimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                tipoRecebimento_C.Add(tipoRecebimento);
            }
            return tipoRecebimento_C;
        }
    }
}

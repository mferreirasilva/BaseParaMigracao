using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{

    public class OrigemRendimento_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public OrigemRendimento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void ParametrosIncluirAlterar(OrigemRendimento origemRendimeto)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametrosValue("@CodOri", origemRendimeto.IdOri);
            conexao.AdicionarParametrosValue("@OriRend", origemRendimeto.OriRend);
            if (origemRendimeto.CodBenefPref == null)
            {
                conexao.AdicionarParametrosValue("@CodBenef", 0);
            }
            else
            {
                conexao.AdicionarParametrosValue("@CodBenef", origemRendimeto.CodBenefPref);
            }

            conexao.AdicionarParametrosValue("@CodUserLanc", origemRendimeto.CodUserLanc);
            conexao.AdicionarParametrosValue("@DataLanc", origemRendimeto.DataLanc);
            conexao.AdicionarParametrosValue("@CodUserAlt", origemRendimeto.CodUserAlt);
            conexao.AdicionarParametrosValue("@DataAlt", origemRendimeto.DataAlt);
        }

        public void Inserir(OrigemRendimento origemRendimeto)
        {
            strSql.Append(" INSERT INTO origem_rendimento(Cod_Ori, Ori_Rend,Cod_Benef, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES (@CodOri, @OriRend, @CodBenef, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(origemRendimeto);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(OrigemRendimento origemRendimeto)
        {
            strSql.Append(" UPDATE origem_rendimento SET Ori_Rend = @OriRend , Cod_Benef = @CodBenef, Cod_User_Lanc = @CodUserLanc,");
            strSql.Append(" Data_Lanc = @DataLanc, Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Ori =" + origemRendimeto.IdOri);
            ParametrosIncluirAlterar(origemRendimeto);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM origem_rendimento WHERE Cod_Ori =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceIdOriRend()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Origem_Rend] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public OrigemRendimento_C Pesquisa(int? codigo, string nome)
        {
            strSql.Append(" SELECT ori.Cod_Ori, ori.Ori_Rend, ori.Cod_Benef, comp.Nom_Comp,  ori.Cod_User_Lanc, uslanc.Login as UserLanc,");
            strSql.Append(" ori.Data_Lanc, ori.Cod_User_Alt, usAlt.Login as UserAlt, ori.Data_Alt FROM origem_rendimento as ori");
            strSql.Append(" LEFT JOIN comprador comp ON ori.Cod_Benef = comp.Cod_Comp");
            strSql.Append(" JOIN usuario as usAlt ON ori.Cod_User_Alt = usAlt.Cod_User");
            strSql.Append(" LEFT JOIN usuario as uslanc ON ori.Cod_User_Lanc = uslanc.Cod_User");
             strSql.Append(" WHERE 1 = 1");
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND Cod_Ori LIKE '%{0}%'", codigo);
            }
            if (!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND Ori_Rend LIKE '%{0}%'", nome);
            }
            strSql.Append(" ORDER BY Ori_Rend");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var lista = new OrigemRendimento_C();
            foreach (DataRow linha in dt.Rows)
            {
                var origemRendimento = new OrigemRendimento();
                origemRendimento.IdOri = Convert.ToInt32(linha["Cod_Ori"]);
                origemRendimento.OriRend = Convert.ToString(linha["Ori_Rend"]);
                origemRendimento.CodBenefPref = Convert.ToInt32(linha["Cod_Benef"]);
                origemRendimento.NomBenef = Convert.ToString(linha["Nom_Comp"]);
                origemRendimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                origemRendimento.UserLanc = Convert.ToString(linha["UserLanc"]);
                origemRendimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                origemRendimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                origemRendimento.UserAlt = Convert.ToString(linha["UserAlt"]);
                origemRendimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                lista.Add(origemRendimento);
            }
            return lista;
        }

        public DataTable Beneficiario()
        {
            strSql.Append(" SELECT Cod_Comp, Nom_Comp FROM Comprador ORDER BY Nom_Comp");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }
    }
}

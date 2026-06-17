using C_Modelo;
using C_Objeto_Transferencia;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class LancamentoRendimento_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();
        string anoFiltro = DateTime.Now.Year.ToString();

        public LancamentoRendimento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void ParametrosInserirAlterar(LancamentoRendimento_M lancamentoRendimento_M)
        {
            conexao.AdicionarParametrosValue("@IdRend", lancamentoRendimento_M.IdRend);
            conexao.AdicionarParametrosValue("@DataReceb", lancamentoRendimento_M.DataReceb);
            conexao.AdicionarParametrosValue("@RendDesc", lancamentoRendimento_M.RendDesc);
            conexao.AdicionarParametrosValue("@CodOri", lancamentoRendimento_M.CodOri);
            conexao.AdicionarParametrosValue("@CodBenef", lancamentoRendimento_M.CodBenef);
            conexao.AdicionarParametrosValue("@CodUserLanc", lancamentoRendimento_M.CodUserLanc);
            conexao.AdicionarParametrosValue("@DataLanc", lancamentoRendimento_M.DataLanc);
            conexao.AdicionarParametrosValue("@CodUserAlt", lancamentoRendimento_M.CodUserAlt);
            conexao.AdicionarParametrosValue("@DataAlt", lancamentoRendimento_M.DataAlt);
        }

        public void Inserir(LancamentoRendimento_M lancamentoRendimento_M)
        {
            strSql.Append(" INSERT INTO lancamento_rendimento(Id_Rend, Data_Receb, Rend_Desc, Cod_Ori, Cod_Benef, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt)");
            strSql.Append(" VALUES (@IdRend, @DataReceb, @RendDesc, @CodOri, @CodBenef, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosInserirAlterar(lancamentoRendimento_M);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(LancamentoRendimento_M lancamentoRendimento_M)
        {
            strSql.Append(" UPDATE lancamento_rendimento SET Data_Receb = @DataReceb, Cod_Ori = @CodOri, Cod_Benef = @CodBenef, Rend_Desc = @RendDesc,");
            strSql.Append(" Cod_User_Lanc = @CodUserLanc, Data_Lanc = @DataLanc, Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Id_Rend =" + lancamentoRendimento_M.IdRend);
            ParametrosInserirAlterar(lancamentoRendimento_M);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            conexao.LimparParametros();
            strSql.Append(" DELETE FROM lancamento_rendimento WHERE Id_Rend =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
             strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + " ].[dbo].[Seq_Lanc_Rend] as resultado");
             return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado")); 
        }

        private void ParametrosConsultarPesquisar(CarregaDataGridRendimento_MC carregaDAtaGrid_MC, CommandType commandType, string text)
        {
            DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);
            foreach (DataRow linha in dt.Rows)
            {
                var carregaDAtaGrid = new CarregaDataGridRendimento_M();
                carregaDAtaGrid.IdRend = Convert.ToInt32(linha["Id_Rend"]);
                carregaDAtaGrid.IdReceb = Convert.ToInt32(linha["Id_Receb"]);
                carregaDAtaGrid.DataReceb = Convert.ToDateTime(linha["Data_Receb"]);
                carregaDAtaGrid.CodBenef = Convert.ToInt32(linha["Cod_Benef"]);
                carregaDAtaGrid.Benef = Convert.ToString(linha["Nom_Comp"]);
                carregaDAtaGrid.CodOri = Convert.ToInt32(linha["Cod_Ori"]);
                carregaDAtaGrid.Origem = Convert.ToString(linha["Ori_Rend"]);
                carregaDAtaGrid.RendDesc = Convert.ToString(linha["Rend_Desc"]);
                carregaDAtaGrid.ValorTotal = Convert.ToString(linha["Valor_Receb"]);
                carregaDAtaGrid.ValPagto1 = Convert.ToString(linha["Valor_Pagto1"]);
                carregaDAtaGrid.ValPagto2 = Convert.ToString(linha["Valor_Pagto2"]);
                carregaDAtaGrid.ValPagto3 = Convert.ToString(linha["Valor_Pagto3"]);
                carregaDAtaGrid.CodPagto1 = Convert.ToInt32(linha["Cod_Pagto1"]);
                carregaDAtaGrid.CodPagto2 = Convert.ToInt32(linha["Cod_Pagto2"]);
                carregaDAtaGrid.CodPagto3 = Convert.ToInt32(linha["Cod_Pagto3"]);
                carregaDAtaGrid.NomePagto1 = Convert.ToString(linha["Pagto1"]);
                carregaDAtaGrid.NomePagto2 = Convert.ToString(linha["Pagto2"]);
                carregaDAtaGrid.NomePagto3 = Convert.ToString(linha["Pagto3"]);
                carregaDAtaGrid.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                carregaDAtaGrid.UserLanc = Convert.ToString(linha["UserLanc"]);
                carregaDAtaGrid.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                carregaDAtaGrid.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                carregaDAtaGrid.UserAlt = Convert.ToString(linha["UserAlt"]);
                carregaDAtaGrid.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                carregaDAtaGrid_MC.Add(carregaDAtaGrid);
            }
        }


        public DataTable Beneficiario()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Comp, Nom_Comp FROM Comprador ORDER BY Nom_Comp");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable FormaPagamento()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Pagto, Nom_Pagto FROM Forma_Pagamento WHERE Nom_Pagto <> 'Pendente' ORDER BY Nom_Pagto");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        public DataTable OrigemRecebimento()
        {
            conexao.LimparParametros();
            strSql.Append(" SELECT Cod_Ori, Ori_Rend FROM origem_rendimento ORDER BY Ori_Rend");
            DataTable dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            return dt;
        }

        //public DataSet Pesquisa(string nome, int? codigo) 
        //{
        //    StringBuilder listar = new StringBuilder();      
        //    listar.Append("SELECT lr.ID_Rend, rb.Id_Receb, lr.Data_Receb, lr.Cod_Ori, ori.Ori_Rend, lr.Rend_Desc, rb.Cod_Pagto1," +
        //                    "fp.Nom_Pagto as Pagto1, rb.Valor_Pagto1, rb.Cod_Pagto2, fp.Nom_Pagto as Pagto2, rb.Valor_Pagto2, rb.Cod_Pagto3," +
        //                    "fp.Nom_Pagto as Pagto3, rb.Valor_Pagto3, rb.Valor_Receb, lr.Cod_Benef, comp.Nom_Comp, lr.Cod_User_Lanc, userLanc.Login as UserLanc," +
        //                    "lr.Data_Lanc, lr.Cod_User_Alt, userAlt.Login as UserAlt, lr.Data_Alt FROM lancamento_rendimento as lr JOIN origem_rendimento as ori ON (lr.Cod_Ori = ori.Cod_Ori)"+
        //                    "JOIN comprador comp ON (lr.Cod_Benef = comp.Cod_Comp)"+
        //                    "JOIN recebimento rb ON (lr.ID_Rend = rb.Id_Rend)"+
        //                    "JOIN forma_pagamento fp ON (rb.Cod_Pagto1 = fp.Cod_Pagto)"+
        //                    "JOIN usuario userLanc ON (lr.Cod_User_Lanc = userLanc.Cod_User)"+
        //                    "JOIN usuario userAlt ON (lr.Cod_User_Alt = userAlt.Cod_User)");
        //    if ((codigo != null))
        //    {
        //        listar.Append("WHERE (lr.ID_Rend = " + codigo + ")");  
        //    }
        //    listar.Append("AND   ('" + nome + "' IS NULL  OR lr.Rend_Desc LIKE '%' +" + nome + " +'%')");
        //    listar.Append("ORDER BY lr.Data_Receb DESC;");
        //    return conexao.Preenche(listar.ToString());
        //}


        public LancamentoRendimento_C pesquisa_codigo(string nome, int? codigo, int listarTodos)
        {
            var listar = new StringBuilder();
            listar.Append(" SELECT lr.ID_Rend, rb.Id_Receb, lr.Data_Receb, lr.Cod_Ori, ori.Ori_Rend, lr.Rend_Desc, rb.Cod_Pagto1,");
            listar.Append(" fp1.Nom_Pagto as Pagto1, rb.Valor_Pagto1, rb.Cod_Pagto2, fp2.Nom_Pagto as Pagto2, rb.Valor_Pagto2, rb.Cod_Pagto3,");
            listar.Append(" fp3.Nom_Pagto as Pagto3, rb.Valor_Pagto3, rb.Valor_Receb, lr.Cod_Benef, comp.Nom_Comp, lr.Cod_User_Lanc, userLanc.Login as UserLanc,");
            listar.Append(" lr.Data_Lanc, lr.Cod_User_Alt, userAlt.Login as UserAlt, lr.Data_Alt FROM lancamento_rendimento as lr ");
            listar.Append(" JOIN origem_rendimento as ori ON (lr.Cod_Ori = ori.Cod_Ori)");
            listar.Append(" JOIN comprador comp ON (lr.Cod_Benef = comp.Cod_Comp)");
            listar.Append(" JOIN recebimento rb ON (lr.ID_Rend = rb.Id_Rend)");
            listar.Append(" LEFT JOIN forma_pagamento fp1 ON (rb.Cod_Pagto1 = fp1.Cod_Pagto)");
            listar.Append(" LEFT JOIN forma_pagamento fp2 ON (rb.Cod_Pagto2 = fp2.Cod_Pagto)");
            listar.Append(" LEFT JOIN forma_pagamento fp3 ON (rb.Cod_Pagto3 = fp3.Cod_Pagto)");
            listar.Append(" JOIN usuario userLanc ON (lr.Cod_User_Lanc = userLanc.Cod_User)");
            listar.Append(" JOIN usuario userAlt ON (lr.Cod_User_Alt = userLanc.Cod_User)");

            if ((codigo != null))
            {
                listar.Append(" WHERE (lr.ID_Rend = " + codigo + ")");
                listar.Append(" OR (lr.Rend_Desc LIKE '%' +'" + nome + "' +'%')");
            }
            else
            {
                listar.Append(" WHERE (lr.Rend_Desc LIKE '%' +'" + nome + "' +'%')");
            }
            if ( listarTodos == 1)
            {
                listar.Append(" AND (CONVERT(nvarchar(4), LR.DATA_RECEB, 112) = " + anoFiltro + ")");
            }

            //if (!string.IsNullOrEmpty(descricao)) listar.AppendFormat(" WHERE lr.Rend_Desc like '%{0}%'", descricao);
            var lista = new LancamentoRendimento_C();
            var reader = conexao.RetornaDataReader(listar.ToString());
            while (reader.Read())
            {
                //Se Deixar o reader.GetOrdinal("Nome Da Coluna")); ele traz a posição da coluna (0,1,2,3....) como resultado e não o valor da coluna
                //Para Utilizar GetInt32(posição da coluna), antes tem que fazer conversão de NULL para 0.
                var lanRendimento = new LancamentoRendimento();
                lanRendimento.IdRend = (reader["ID_Rend"] == DBNull.Value ? lanRendimento.IdRend : Convert.ToInt32(reader[0]));
                lanRendimento.IdReceb = (reader["Id_Receb"] == DBNull.Value ? lanRendimento.IdReceb : Convert.ToInt32(reader[1]));
                lanRendimento.DataReceb = (reader["Data_Receb"] == DBNull.Value ? lanRendimento.DataReceb : reader.GetDateTime(2));
                lanRendimento.CodOri = (reader["Cod_Ori"] == DBNull.Value ? lanRendimento.CodOri : Convert.ToInt32(reader[3]));
                lanRendimento.Origem = (reader["Ori_Rend"] == DBNull.Value ? lanRendimento.Origem : reader.GetString(4));
                lanRendimento.RendDesc = (reader["Rend_Desc"] == DBNull.Value ? lanRendimento.RendDesc : reader.GetString(5));
                lanRendimento.CodPagto1 = (reader["Cod_Pagto1"] == DBNull.Value ? lanRendimento.CodPagto1 : Convert.ToInt32(reader[6]));
                lanRendimento.NomePagto1 = (reader["Pagto1"] == DBNull.Value ? lanRendimento.NomePagto1 : reader.GetString(7));
                lanRendimento.ValPagto1 = (reader["Valor_Pagto1"] == DBNull.Value ? lanRendimento.ValPagto1 : reader.GetString(8));
                lanRendimento.CodPagto2 = (reader["Cod_Pagto2"] == DBNull.Value ? lanRendimento.CodPagto2 : Convert.ToInt32(reader[9]));
                lanRendimento.NomePagto2 = (reader["Pagto2"] == DBNull.Value ? lanRendimento.NomePagto2 : reader.GetString(10));
                lanRendimento.ValPagto2 = (reader["Valor_Pagto2"] == DBNull.Value ? lanRendimento.ValPagto2 : reader.GetString(11));
                lanRendimento.CodPagto3 = (reader["Cod_Pagto3"] == DBNull.Value ? lanRendimento.CodPagto3 : Convert.ToInt32(reader[12]));
                lanRendimento.NomePagto3 = (reader["Pagto3"] == DBNull.Value ? lanRendimento.NomePagto3 : reader.GetString(13));
                lanRendimento.ValPagto3 = (reader["Valor_Pagto3"] == DBNull.Value ? lanRendimento.ValPagto3 : reader.GetString(14));
                lanRendimento.ValorTotal = (reader["Valor_Receb"] == DBNull.Value ? lanRendimento.ValorTotal : reader.GetString(15));
                lanRendimento.CodBenef = (reader["Cod_Benef"] == DBNull.Value ? lanRendimento.CodBenef : Convert.ToInt32(reader[16]));
                lanRendimento.Benef = (reader["Nom_Comp"] == DBNull.Value ? lanRendimento.Benef : reader.GetString(17));
                lanRendimento.CodUserLanc = (reader["Cod_User_Lanc"] == DBNull.Value ? lanRendimento.CodUserLanc : Convert.ToInt32(reader[18]));
                lanRendimento.UserLanc = (reader["UserLanc"] == DBNull.Value ? lanRendimento.UserLanc : reader.GetString(19));
                lanRendimento.DataLanc = (reader["Data_Lanc"] == DBNull.Value ? lanRendimento.DataLanc : reader.GetDateTime(20));
                lanRendimento.CodUserAlt = (reader["Cod_User_Alt"] == DBNull.Value ? lanRendimento.CodUserAlt : Convert.ToInt32(reader[21]));
                lanRendimento.UserAlt = (reader["UserAlt"] == DBNull.Value ? lanRendimento.UserAlt : reader.GetString(22));
                lanRendimento.DataAlt = (reader["Data_Alt"] == DBNull.Value ? lanRendimento.DataAlt : reader.GetDateTime(23));
                lista.Add(lanRendimento);
            }
            conexao.Desconectar();
            return lista;
        }

        public CarregaDataGridRendimento_MC Pesquisa(string nome, int? codigo, int listarTodos)
        {
            var c = new CarregaDataGridRendimento_MC();
            StringBuilder listar = new StringBuilder();
            listar.Append(" SELECT lr.ID_Rend, rb.Id_Receb, lr.Data_Receb, lr.Cod_Ori, ori.Ori_Rend, lr.Rend_Desc, rb.Cod_Pagto1,");
            listar.Append(" fp1.Nom_Pagto as Pagto1, rb.Valor_Pagto1, rb.Cod_Pagto2, fp2.Nom_Pagto as Pagto2, rb.Valor_Pagto2, rb.Cod_Pagto3,");
            listar.Append(" fp3.Nom_Pagto as Pagto3, rb.Valor_Pagto3, rb.Valor_Receb, lr.Cod_Benef, comp.Nom_Comp, lr.Cod_User_Lanc, userLanc.Login as UserLanc,");
            listar.Append(" lr.Data_Lanc, lr.Cod_User_Alt, userAlt.Login as UserAlt, lr.Data_Alt FROM lancamento_rendimento as lr");
            listar.Append(" JOIN origem_rendimento as ori ON (lr.Cod_Ori = ori.Cod_Ori)");
            listar.Append(" JOIN comprador comp ON (lr.Cod_Benef = comp.Cod_Comp)");
            listar.Append(" JOIN recebimento rb ON (lr.ID_Rend = rb.Id_Rend)");
            listar.Append(" LEFT JOIN forma_pagamento as fp1 ON (rb.Cod_Pagto1 = fp1.Cod_Pagto)");
            listar.Append(" LEFT JOIN forma_pagamento as fp2 ON (rb.Cod_Pagto2 = fp2.Cod_Pagto)");
            listar.Append(" LEFT JOIN forma_pagamento as fp3 ON (rb.Cod_Pagto3 = fp3.Cod_Pagto)");
            listar.Append(" JOIN usuario userLanc ON (lr.Cod_User_Lanc = userLanc.Cod_User)");
            listar.Append(" JOIN usuario userAlt ON (lr.Cod_User_Alt = userAlt.Cod_User)");
            if ((codigo != null))
            {
                listar.Append(" WHERE (lr.ID_Rend = " + codigo + ")");
                listar.Append(" OR (lr.Rend_Desc LIKE '%' +'" + nome + "' +'%')");
            }
            else
            {
                listar.Append(" WHERE (lr.Rend_Desc LIKE '%' +'" + nome + "' +'%')");
            }

            if (listarTodos == 0)
            {
                listar.Append(" AND (CONVERT(nvarchar(4), LR.DATA_RECEB, 112) = " + anoFiltro + ")");
            }

            listar.Append(" ORDER BY lr.Data_Receb DESC;");
            ParametrosConsultarPesquisar(c, CommandType.Text, listar.ToString());
            return c;
        }
    }
}

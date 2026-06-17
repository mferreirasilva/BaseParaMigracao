using C_Modelo;
using System;
using System.Data;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class FormaPagamento_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public FormaPagamento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        private void ParametrosIncluirAlterar(FormaPagamento_M formaPagamento_M)
        {
            conexao.LimparParametros();
            conexao.AdicionarParametros("@CodPagto", formaPagamento_M.CodPagto);
            conexao.AdicionarParametros("@NomPagto", formaPagamento_M.NomPagto);
            conexao.AdicionarParametros("@TipoPagto", formaPagamento_M.TipoPagto);
            conexao.AdicionarParametros("@Ativo", formaPagamento_M.Ativo);
            conexao.AdicionarParametros("@CodUserLanc", formaPagamento_M.CodUserLanc);
            conexao.AdicionarParametros("@DataLanc", formaPagamento_M.DataLanc);
            conexao.AdicionarParametros("@CodUserAlt", formaPagamento_M.CodUserAlt);
            conexao.AdicionarParametros("@DataAlt", formaPagamento_M.DataAlt);

        }
        public void Inserir(FormaPagamento_M formaPagamento_M)
        {
            strSql.Append(" INSERT INTO forma_pagamento(Cod_Pagto, Nom_Pagto, Tipo_Pagto, Ativo, Cod_User_Lanc, Data_Lanc, Cod_User_Alt, Data_Alt )");
            strSql.Append(" VALUES (@CodPagto, @NomPagto, @TipoPagto, @Ativo, @CodUserLanc, @DataLanc, @CodUserAlt, @DataAlt)");
            ParametrosIncluirAlterar(formaPagamento_M);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(FormaPagamento_M formaPagamento_M)
        {
            strSql.Append(" UPDATE forma_pagamento SET Nom_Pagto = @NomPagto, Tipo_Pagto = @TipoPagto, Ativo = @Ativo, Cod_User_Lanc = @CodUserLanc, ");
            strSql.Append(" Data_Lanc = @DataLanc, Cod_User_Alt = @CodUserAlt, Data_Alt = @DataAlt WHERE Cod_Pagto =" + formaPagamento_M.CodPagto);
            ParametrosIncluirAlterar(formaPagamento_M);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM forma_pagamento WHERE Cod_Pagto =" + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Forma_Pagamento] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }

        public string VerificarExistente(string nome)
        {
                strSql.Append(" SELECT Nom_Pagto FROM forma_pagamento WHERE Nom_Pagto ='" + nome + "'");
                return conexao.ExecutaVerificacao(strSql.ToString(), "Nom_Pagto");
        }

        public FormaPagmento_L Pesquisa(int? codigo, string nome, int ativo)
        {
            strSql.Append(" SELECT * FROM forma_pagamento WHERE 1 = 1");
            if (codigo > 0)
            {
                strSql.AppendFormat(" AND Cod_Pagto LIKE '%{0}%'",codigo);
            }
            if(!string.IsNullOrEmpty(nome))
            {
                strSql.AppendFormat(" AND Nom_Pagto LIKE '%{0}%'", nome);
            }
            if (ativo == 1)
            {
                strSql.AppendFormat(" AND Ativo = {0}", ativo);
            }
            strSql.Append(" ORDER BY Nom_Pagto ");
            var dt = conexao.ExecutarConsultaDataTable(CommandType.Text, strSql.ToString());
            var lista = new FormaPagmento_L();
            foreach (DataRow linha in dt.Rows)
            {
                var formaPagamento_M = new FormaPagamento_M();
                formaPagamento_M.CodPagto = Convert.ToInt32(linha["Cod_Pagto"]);
                formaPagamento_M.NomPagto = Convert.ToString(linha["Nom_Pagto"]);
                formaPagamento_M.TipoPagto = Convert.ToBoolean(linha["Tipo_Pagto"]);
                formaPagamento_M.Ativo = Convert.ToBoolean(linha["Ativo"]);
                formaPagamento_M.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
                formaPagamento_M.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
                formaPagamento_M.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
                formaPagamento_M.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
                lista.Add(formaPagamento_M);
            }
            return lista;
        }
    }
}

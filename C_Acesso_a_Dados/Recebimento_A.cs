using System;
using System.Data;
using C_Objeto_Transferencia;
using C_Modelo;
using System.Text;

namespace C_Acesso_a_Dados
{
    public class Recebimento_A
    {
        private ConexaoDados conexao;
        StringBuilder strSql = new StringBuilder();

        public Recebimento_A(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        public void ParametrosIncluirAlterar(Recebimento_M recebimento_M)
        {
            conexao.AdicionarParametrosValue("@IdRend", recebimento_M.IdRecebPagto);
            conexao.AdicionarParametrosValue("@IdReceb", recebimento_M.IdReceb);
            conexao.AdicionarParametrosValue("@CodPagto1", recebimento_M.CodPagto1);
            conexao.AdicionarParametrosValue("@CodPagto2", recebimento_M.CodPagto2);
            conexao.AdicionarParametrosValue("@CodPagto3", recebimento_M.CodPagto3);
            conexao.AdicionarParametrosValue("@ValorReceb", recebimento_M.ValorTotal);
            conexao.AdicionarParametrosValue("@ValorPagto1", recebimento_M.ValPagto1);
            conexao.AdicionarParametrosValue("@ValorPagto2", recebimento_M.ValPagto2);
            conexao.AdicionarParametrosValue("@ValorPagto3", recebimento_M.ValPagto3);
        }

        public void Inserir(Recebimento_M recebimento_M)
        {
            conexao.LimparParametros();
            strSql.Append(" INSERT INTO recebimento(Id_Rend, Id_Receb, Cod_Pagto1, Cod_Pagto2, Cod_Pagto3, Valor_Receb, Valor_Pagto1, Valor_Pagto2, Valor_Pagto3)");
            strSql.Append(" VALUES (@IdRend, @IdReceb, @CodPagto1, @CodPagto2, @CodPagto3, @ValorReceb, @ValorPagto1, @ValorPagto2, @ValorPagto3)");
            ParametrosIncluirAlterar(recebimento_M);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Alterar(Recebimento_M recebimento_M)
        {
            conexao.LimparParametros();
            strSql.Append(" UPDATE recebimento SET Id_Rend = @IdRend, Cod_Pagto1 = @CodPagto1, Cod_Pagto2 = @CodPagto2, Cod_Pagto3 = @CodPagto3,");
            strSql.Append(" Valor_Receb = @ValorReceb, Valor_Pagto1 = @ValorPagto1, Valor_Pagto2 = @ValorPagto2, Valor_Pagto3 = @ValorPagto3 ");
            strSql.Append(" WHERE Id_Receb =" + recebimento_M.IdReceb);
            ParametrosIncluirAlterar(recebimento_M);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public void Excluir(int codigo)
        {
            strSql.Append(" DELETE FROM recebimento WHERE Id_Receb = " + codigo);
            conexao.ExecutarComandosNonQuery(strSql.ToString());
        }

        public int SequenceID()
        {
            strSql.Append(" SELECT NEXT VALUE FOR [" + DadosDaConexao.banco + "].[dbo].[Seq_Id_Recebimento] as resultado");
            return Convert.ToInt32(conexao.ExecutaDataReader(strSql.ToString(), "resultado"));
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;
using C_Objeto_Transferencia;
using C_Acesso_a_Dados;
using C_Modelo;

namespace C_Negocios
{
    public class LancamentoRendimento_N
    {

        private ConexaoDados conexao;

        public LancamentoRendimento_N(ConexaoDados cx)
        {
            this.conexao = cx;
        }

        //public string Inserir(LancamentoRendimento lancamentoRendimento)
        //{
        //    try
        //    {
        //        LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);

        //        idLancamentoRendimento = lancamentoRendimento_A.Inserir(lancamentoRendimento);
        //        return idLancamentoRendimento;
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}

        //public string Alterar(LancamentoRendimento lancamentoRendimento)
        //{
        //    try
        //    {
        //        LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
        //        idLancamentoRendimento = lancamentoRendimento_A.Alterar(lancamentoRendimento);
        //        return idLancamentoRendimento;
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}

        //public string Excluir(int codigo)
        //{
        //    try
        //    {
        //        LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
        //        idLancamentoRendimento = lancamentoRendimento_A.Excluir(codigo);
        //        return idLancamentoRendimento;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        //public DataTable CarregaBeneficiario()
        //{
        //    try
        //    {
        //        LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
        //        return lancamentoRendimento_A.Beneficiario();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        //public DataTable CarregaFormaPagamento()
        //{
        //    try
        //    {
        //        LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
        //        return lancamentoRendimento_A.FormaPagamento();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        //public DataTable CarregaOrigemRecebimento()
        //{
        //    try
        //    {
        //        LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
        //        return lancamentoRendimento_A.OrigemRecebimento();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        ////private void ParametrosConsultarPesquisar(LancamentoRendimento_C lancamentoRendimento_C, CommandType commandType, string text)
        ////{
        ////    DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);
        ////    foreach (DataRow linha in dt.Rows)
        ////    {
        ////        LancamentoRendimento lancamentoRendimento = new LancamentoRendimento();
        ////        lancamentoRendimento.IdRend = Convert.ToInt32(linha["Id_Rend"]);
        ////        lancamentoRendimento.DataReceb = Convert.ToDateTime(linha["Data_Receb"]);
        ////        lancamentoRendimento.Origem = Convert.ToString(linha["Ori_Rend"]);
        ////        lancamentoRendimento.RendDesc = Convert.ToString(linha["Rend_Desc"]);
        ////        lancamentoRendimento.NomePagto = Convert.ToString(linha["Nom_Pagto"]);
        ////        lancamentoRendimento.Valor = Convert.ToString(linha["Valor"]);
        ////        lancamentoRendimento.Benef = Convert.ToString(linha["Nom_Comp"]);
        ////        lancamentoRendimento.UserLanc = Convert.ToString(linha["UserLanc"]);
        ////        lancamentoRendimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
        ////        lancamentoRendimento.UserAlt = Convert.ToString(linha["UserAlt"]);
        ////        lancamentoRendimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
        ////        lancamentoRendimento_C.Add(lancamentoRendimento);
        ////    }         
        ////}  

        ////private DataTable ParametrosConsultarPesquisar(CommandType commandType, string text)
        ////{
        ////    DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);
        ////    foreach (DataRow linha in dt.Rows)
        ////    {
        ////        LancamentoRendimento lancamentoRendimento = new LancamentoRendimento();
        ////        lancamentoRendimento.IdRend = Convert.ToInt32(linha["Id_Rend"]);
        ////        //lancamentoRendimento.IdPagto = Convert.ToInt32(linha["Id_Pagto"]);
        ////        lancamentoRendimento.DataReceb = Convert.ToDateTime(linha["Data_Receb"]);
        ////        lancamentoRendimento.Benef = Convert.ToString(linha["Nom_Comp"]);
        ////        lancamentoRendimento.Origem = Convert.ToString(linha["Ori_Rend"]);
        ////        lancamentoRendimento.RendDesc = Convert.ToString(linha["Rend_Desc"]);
        ////        lancamentoRendimento.Valor = Convert.ToString(linha["Val_Rend"]);
        ////        lancamentoRendimento.ValPagto1 = Convert.ToString(linha["Val_Pagto1"]);
        ////        lancamentoRendimento.ValPagto2 = Convert.ToString(linha["Val_Pagto2"]);
        ////        lancamentoRendimento.ValPagto3 = Convert.ToString(linha["Val_Pagto3"]);
        ////        lancamentoRendimento.NomePagto1 = Convert.ToString(linha["Pagto1"]);
        ////        lancamentoRendimento.NomePagto2 = Convert.ToString(linha["Pagto2"]);
        ////        lancamentoRendimento.NomePagto3 = Convert.ToString(linha["Pagto3"]);
        ////        lancamentoRendimento.UserLanc = Convert.ToString(linha["UserLanc"]);
        ////        lancamentoRendimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
        ////        lancamentoRendimento.UserAlt = Convert.ToString(linha["UserAlt"]);
        ////        lancamentoRendimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
        ////    }
        ////    return dt;

        ////}

        ////public DataTable CarregaDados(int? codigo, string descricao)
        ////{
        ////    DataTable dt = new DataTable();
        ////    try
        ////    {
        ////        conexao.LimparParametros();
        ////        if (codigo != null)
        ////        {
        ////            conexao.AdicionarParametrosValue("Id", codigo);
        ////        }
        ////        if (descricao != null)
        ////        {
        ////            conexao.AdicionarParametrosValue("Descricao", descricao);
        ////        }
        ////        dt = ParametrosConsultarPesquisar(CommandType.StoredProcedure, "ProcConsultarLancamentoRendimento");
        ////        return dt; ;

        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        throw new Exception(ex.Message);
        ////    }
        ////}

        //private void ParametrosConsultarPesquisar(LancamentoRendimento_C lancamentoRendimento_C, CommandType commandType, string text)
        //{
        //    DataTable dt = conexao.ExecutarConsultaDataTable(commandType, text);
        //    foreach (DataRow linha in dt.Rows)
        //    {
        //        LancamentoRendimento lancamentoRendimento = new LancamentoRendimento();
        //        lancamentoRendimento.IdRend = Convert.ToInt32(linha["Id_Rend"]);
        //        lancamentoRendimento.IdPagto = Convert.ToInt32(linha["Id_Pagto"]);
        //        lancamentoRendimento.DataReceb = Convert.ToDateTime(linha["Data_Receb"]);
        //        lancamentoRendimento.CodBenef = Convert.ToInt32(linha["Cod_Benef"]);
        //        lancamentoRendimento.Benef = Convert.ToString(linha["Nom_Comp"]);
        //        lancamentoRendimento.CodOri = Convert.ToInt32(linha["Cod_Ori"]);
        //        lancamentoRendimento.Origem = Convert.ToString(linha["Ori_Rend"]);
        //        lancamentoRendimento.RendDesc = Convert.ToString(linha["Rend_Desc"]);
        //        lancamentoRendimento.ValorTotal = Convert.ToString(linha["Val_Rend"]);
        //        lancamentoRendimento.ValPagto1 = Convert.ToString(linha["Val_Pagto1"]);
        //        lancamentoRendimento.ValPagto2 = Convert.ToString(linha["Val_Pagto2"]);
        //        lancamentoRendimento.ValPagto3 = Convert.ToString(linha["Val_Pagto3"]);
        //        lancamentoRendimento.NomePagto1 = Convert.ToString(linha["Pagto1"]);
        //        lancamentoRendimento.NomePagto2 = Convert.ToString(linha["Pagto2"]);
        //        lancamentoRendimento.NomePagto3 = Convert.ToString(linha["Pagto3"]);
        //        lancamentoRendimento.CodPagto1 = Convert.ToInt32(linha["Cod_Pagto1"]);
        //        lancamentoRendimento.CodPagto2 = Convert.ToInt32(linha["Cod_Pagto2"]);
        //        lancamentoRendimento.CodPagto3 = Convert.ToInt32(linha["Cod_Pagto3"]);
        //        lancamentoRendimento.CodUserLanc = Convert.ToInt32(linha["Cod_User_Lanc"]);
        //        lancamentoRendimento.UserLanc = Convert.ToString(linha["UserLanc"]);
        //        lancamentoRendimento.DataLanc = Convert.ToDateTime(linha["Data_Lanc"]);
        //        lancamentoRendimento.CodUserAlt = Convert.ToInt32(linha["Cod_User_Alt"]);
        //        lancamentoRendimento.UserAlt = Convert.ToString(linha["UserAlt"]);
        //        lancamentoRendimento.DataAlt = Convert.ToDateTime(linha["Data_Alt"]);
        //        lancamentoRendimento_C.Add(lancamentoRendimento);
        //    }


        //}
        //public LancamentoRendimento_C CarregaDados(int? codigo, string descricao)
        //{
        //    DataTable dt = new DataTable();
        //    LancamentoRendimento_C lancamentoRendimento_C = new LancamentoRendimento_C();
        //    try
        //    {
        //        conexao.LimparParametros();
        //        if (codigo != null)
        //        {
        //            conexao.AdicionarParametrosValue("Id", codigo);
        //        }
        //        if (descricao != null)
        //        {
        //            conexao.AdicionarParametrosValue("Descricao", descricao);
        //        }
        //        ParametrosConsultarPesquisar(lancamentoRendimento_C, CommandType.StoredProcedure, "ProcConsultarLancamentoRendimento");
        //        return lancamentoRendimento_C;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        //public string NewID()
        //{
        //    LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
        //    string seqId;
        //    try
        //    {
        //        seqId = lancamentoRendimento_A.SequenceID();
        //        return seqId;
        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.Message;
        //    }
        //}

        public void Inserir(LancamentoRendimento_M lancamentoRendimento_M)
        {
                new LancamentoRendimento_A(conexao).Inserir(lancamentoRendimento_M);
        }

        public void Alterar(LancamentoRendimento_M lancamentoRendimento_M)
        {
                new LancamentoRendimento_A(conexao).Alterar(lancamentoRendimento_M);           
        }

        public void Excluir(int codigo)
        {
                new LancamentoRendimento_A(conexao).Excluir(codigo);         
        }

        public int NewID()
        {
            var cx = new ConexaoDados(DadosDaConexao.StringDaConexao);
            cx.Conectar();
            try
            {
                return new LancamentoRendimento_A(cx).SequenceID();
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

        public CarregaDataGridRendimento_MC CarregaDataGridRendimento_MC(string nome, int? codigo, int listarTodos)
        {
            try
            {
                return new LancamentoRendimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Pesquisa(nome, codigo, listarTodos);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaBeneficiario()
        {
            try
            {
                return new LancamentoRendimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).Beneficiario();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaFormaPagamento()
        {
            try
            {
                LancamentoRendimento_A lancamentoRendimento_A = new LancamentoRendimento_A(conexao);
                return new LancamentoRendimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).FormaPagamento();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public DataTable CarregaOrigemRecebimento()
        {
            try
            {
                return new LancamentoRendimento_A(new ConexaoDados(DadosDaConexao.StringDaConexao)).OrigemRecebimento();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}

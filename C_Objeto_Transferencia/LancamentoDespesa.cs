using System;

namespace C_Objeto_Transferencia
{
    public class LancamentoDespesa
    {
      
        public int IdDesp { get; set; }
        public DateTime DataDesp { get; set; }
        public DateTime DataVenc { get; set; }
        public string DescDesp { get; set; }
        public string CatDesp { get; set; }
        public string DetDesp { get; set; }
        public string PagRel { get; set; }
        public double ValDesp { get; set; }
        public double ValDesc { get; set; }
        public double ValJuros { get; set; }
        public double ValPagto1 { get; set; }
        public string NomPagto1 { get; set; }
        public double ValPagto2 { get; set; }
        public string NomPagto2 { get; set; }
        public double ValPagto3 { get; set; }
        public string NomPagto3 { get; set; }
        public double ValTotal { get; set; }
        public string NomComp { get; set; }
        public string PagRecor { get; set; }
        public int NumRecor { get; set; }
        public string PagParc { get; set; }
        public DateTime? DataPagto { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int IdParc { get; set; }
        public int? CodDesp { get; set; }
        public int? CodCat { get; set; }
        public int? CodComp { get; set; }
        public int contador { get; set; }
        public int QtdRecor { get; set; }
        
        public int? IdPagto { get; set; }
        public int SeqRecor { get; set; }
        public string PagRecorPagto { get; set; }
        public int SeqRecorPagto { get; set; }
        public int SeqRecorExclusao { get; set; }
        public int IdDespPagto { get; set; }//Id despesa para inserção Pagamento, se utilizar o IdDesp o sistema identifica como alteração
        public int QtdParc { get; set; }
        public string ValParcRecor { get; set; }
        public int NumParc { get; set; }
        public int SeqParc { get; set; }
        public int CodPagto1 { get; set; }
        public int CodPagto2 { get; set; }
        public int CodPagto3 { get; set; }
        public int SeqIdDesp { get; set; }
        public int SeqIdPagto { get; set; }
        public int SeqLancPagto { get; set; }
        public int AnoRecor { get; set; }
        public int ListarTodos { get; set; }
        public int? IdMetaCat { get; set; }
        public bool FaturaCartao { get; set; }
        public int ContadorNaoPaga { get; set; }
        public string TipoPagto1 { get; set; }
        public string TipoPagto2 { get; set; }
        public string TipoPagto3 { get; set; }
    }
}

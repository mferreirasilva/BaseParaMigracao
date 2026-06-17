using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Modelo
{
    public class Extrato_M
    {
        //Recebimento
        public int IdRend { get; set; }
        public DateTime DataReceb { get; set; }
        public DateTime DataIniReceb { get; set; }
        public DateTime DataFimReceb { get; set; }
        public string RendDesc { get; set; }
        public string Benef { get; set; }
        public string Origem { get; set; }
        public string NomePagtoR1 { get; set; }
        public string ValPagtoR1 { get; set; }
        public string NomePagtoR2 { get; set; }
        public string ValPagtoR2 { get; set; }
        public string NomePagtoR3 { get; set; }
        public string ValPagtoR3 { get; set; }
        public string ValorTotalR { get; set; }
        public int CodBenefR { get; set; }
        public int CodOri { get; set; }
        public int CodPagtoR1 { get; set; }
        public int CodPagtoR2 { get; set; }
        public int CodPagtoR3 { get; set; }  
        
        //Despesas
        public int IdDesp { get; set; }
        public DateTime DataVenc { get; set; }
        public DateTime? DataPagto { get; set; }
        public DateTime DataIniPagto { get; set; }
        public DateTime DataFimPagto { get; set; }
        public DateTime DataDesp { get; set; }
        public string DetDesp { get; set; }
        public string NomComp { get; set; }
        public string PagRel { get; set; }
        public string ValDesc { get; set; }
        public string ValJuros { get; set; }
        public string ValPagto1 { get; set; }
        public string NomPagto1 { get; set; }
        public string ValPagto2 { get; set; }
        public string NomPagto2 { get; set; }
        public string ValPagto3 { get; set; }
        public string NomPagto3 { get; set; }
        public string ValTotal { get; set; }
        public int CodDesp { get; set; }
        public int CodCat { get; set; }
        public int CodComp { get; set; }
        public int CodPagto1 { get; set; }
        public int CodPagto2 { get; set; }
        public int CodPagto3 { get; set; }
    }
}

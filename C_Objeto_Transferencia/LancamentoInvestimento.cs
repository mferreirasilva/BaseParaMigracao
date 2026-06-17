using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Objeto_Transferencia
{
    public class LancamentoInvestimento
    {
        public int IdLancInv { get; set; }
        public string InvDesc { get; set; }
        public int CodPrdInv { get; set; }
        public string PrdDesc { get; set; }
        public int CodTipo { get; set; }
        public string TipDesc { get; set; }
        public string TipCat { get; set; }
        public int CodCrt { get; set; }
        public string CrtDesc { get; set; }
        public int CodObjInv { get; set; }
        public string ObjDesc { get; set; }
        public int? IdDesp { get; set; }
        public DateTime InvData { get; set; }
        public DateTime InvVenc { get; set; }
        public decimal InvRend { get; set; }
        public string InvIdx { get; set; }
        public decimal InvTax { get; set; }
        public string InvRsc { get; set; }
        public decimal InvVlrIni { get; set; }
        public decimal InvVlrAtu { get; set; }
        public decimal InvRendBruAtu { get; set; }
        public decimal InvRendLiqAtu { get; set; }
        public DateTime? InvDtRendAtu { get; set; }
        public string InvDtRes { get; set; }
        public bool GerarDespesa { get; set; }
        public bool InvRecor { get; set; }
        public int? InvQtdRec { get; set; }
        public int? InvNumRec { get; set; }
        public int InvSeqRec { get; set; }
        public int SeqIdInv { get; set; }
        public int Contador { get; set; }
        public int IdSeqMov { get; set; }
        public int InvIdMovto { get; set; }
        public int InvMoeda { get; set; }//33
        public string Moeda { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataAlt { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }

        public decimal InvVlrLiq { get; set; }

        //************* Histórico/Movimentos - Inicial no index 42*******
        public int CodUserLancMov { get; set; }
        public string UserLancMov { get; set; }
        public DateTime DataLancMov { get; set; }
        public int CodUserAltMov { get; set; }
        public string UserAltMov { get; set; }
        public DateTime DataAltMov { get; set; }

        //************ Aporte ***********
        public int IdAporte { get; set; }
        public DateTime DataAporte { get; set; }
        public decimal ValorAporte { get; set; }
        public decimal AporteInicial { get; set; }
        public decimal AporteTotal { get; set; }
        public int CodUserLancApt { get; set; }
        public string UserLancApt { get; set; }
        public DateTime DtLancApt { get; set; }
        public int CodUserAltApt { get; set; }
        public string UserAltApt { get; set; }
        public DateTime DtAltApt { get; set; }
        public int IdSeqApt { get; set; }
        public bool LancAporteIni { get; set; }

        //************ Despesa ***********
        public int?CodDesp { get; set; }
        public string DescDesp { get; set; }
        public int? CodComp { get; set; }
        public string DescComp { get; set; }
        public int? CodTipoPagto { get; set; }
        public string DescTipoPagto { get; set; }

        //************* Histórico/Movimentos ******
        public bool LancMovtoIni { get; set; }

    }
}

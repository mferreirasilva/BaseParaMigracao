using System;

namespace C_Objeto_Transferencia
{
    public class TipoInvestimento
    {
        public int IdTipInv { get; set; }
        public string TipInvDsc { get; set; }
        public string TipInvCat { get; set; }
        public Boolean Ativo { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdTipoInv { get; set; }
    }
}

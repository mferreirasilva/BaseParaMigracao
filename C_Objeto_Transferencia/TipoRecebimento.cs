using System;

namespace C_Objeto_Transferencia
{
    public class TipoRecebimento
    {
        public int IdTipRec { get; set; }
        public string TipRecDsc { get; set; }
        public Boolean Ativo { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdTipoRec { get; set; }
    }
}

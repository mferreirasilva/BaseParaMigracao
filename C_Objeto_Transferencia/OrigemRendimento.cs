using System;

namespace C_Objeto_Transferencia
{
    public class OrigemRendimento
    {
        public int IdOri { get; set; }
        public string OriRend { get; set; }
        public int? CodBenefPref { get; set; }
        public string NomBenef { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdOriRend { get; set; }
    }
}

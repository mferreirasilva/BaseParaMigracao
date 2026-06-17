using System;

namespace C_Objeto_Transferencia
{
   public class Comprador
    {
        public int IdComp { get; set; }
        public string NomComp { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdComp { get; set; }
    }
}

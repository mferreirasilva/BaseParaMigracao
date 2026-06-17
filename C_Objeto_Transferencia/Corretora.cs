using System;

namespace C_Objeto_Transferencia
{
    public class Corretora
    {
        public int IdCorretora { get; set; }
        public string DesCorretora { get; set; }
        public string Banco { get; set; }
        public string Agencia { get; set; }
        public string Conta { get; set; }
        public Boolean Ativo { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdCorretora { get; set; }
    }
}

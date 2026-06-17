using System;

namespace C_Objeto_Transferencia
{
    public class FormaPagamento
    {
        public int IdPagto { get; set; }
        public string NomPagto { get; set; }
        public string TipoPagto { get; set; }
        public Boolean Ativo { get; set; }
        public int UserLanc { get; set; }
        public DateTime DtLanc { get; set; }
        public int UserAlt { get; set; }
        public DateTime DtAlt { get; set; }
    }
}

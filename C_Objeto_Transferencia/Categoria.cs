using System;

namespace C_Objeto_Transferencia
{
    public class Categoria
    {
        public int IdCat { get; set; }
        public String Descricao { get; set; }
        public int SeqIdCat { get; set; }
        public Boolean Ativo { get; set; }
        public int UserLanc { get; set; }
        public DateTime DtLanc { get; set; }
        public int UserAlt { get; set; }
        public DateTime DtAlt { get; set; }
        public Boolean FaturaCartao { get; set; }
        public Boolean CarregarTodos { get; set; }
    }
}

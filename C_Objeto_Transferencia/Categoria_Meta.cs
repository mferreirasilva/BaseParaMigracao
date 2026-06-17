using System;

namespace C_Objeto_Transferencia
{
    public class Categoria_Meta : Categoria
    {
        public int IdMeta { get; set; }
        public int CodCat { get; set; }
        public double ValorMeta { get; set; }
        public DateTime DataMeta { get; set; }
        public int SeqIdMeta { get; set; }
        public int QtdeRecor { get; set; }
        public int NumRecor { get; set; }
        public int IdRecor { get; set; }
        public int AlterarRecor { get; set; }
        public int CodEmpr { get; set; }
        public string AbrevEmpr { get; set; }
        public int UserLancMeta { get; set; }
        public DateTime DtLancMeta { get; set; }
        public int UserAltMeta { get; set; }
        public DateTime DtAltMeta { get; set; }

    }
}

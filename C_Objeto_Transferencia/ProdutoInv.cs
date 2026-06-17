using System;

namespace C_Objeto_Transferencia
{
    public class ProdutoInv
    {
        public int IdPrdInv { get; set; }
        public string PrdDsc { get; set; }
        public int? PrdTipo { get; set; }
        public string PrdDescTipo { get; set; }
        public string CatInv { get; set; }
        public Boolean Ativo { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdProInv { get; set; }
    }
}

using System;

namespace C_Objeto_Transferencia
{
    public class ObjetivoInv
    {
        public int IdObjInv { get; set; }
        public string ObjDesc { get; set; }
        public decimal ObjVlr { get; set; }
        public decimal ObjVlrAtual { get; set; }
        public DateTime ObjDataLimite { get; set; }
        public string ObjDataAnalise { get; set; }
        public Boolean Ativo { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdObjInv { get; set; }
        public int CodEmpr { get; set; }
        public string AbrevEmpr { get; set; }
    }
}

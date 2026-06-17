using System;

namespace C_Objeto_Transferencia
{
    public class Despesa
    {
        public int IdDesp { get; set; }
        public string DescDesp { get; set; }
        public int IdCategoria { get; set; }
        public int? IdComprador { get; set; }
        public string DescCategoria { get; set; }
        public string DescComprador { get; set; }
        public int? TipoDesp { get; set; }
        public string NomeTipoDesp { get; set; }
        public Boolean Ativo { get; set; }  
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int SeqIdDesp { get; set; }

    }
}

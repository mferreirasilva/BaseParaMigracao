using System;

namespace C_Modelo
{
   public class CarregaDataGridRendimento_M
    {
        public int IdRend { get; set; }
        public DateTime DataReceb { get; set; }
        public string RendDesc { get; set; }   
        public string Benef { get; set; }     
        public string Origem { get; set; }  
        public string NomePagto1 { get; set; }
        public string ValPagto1 { get; set; }     
        public string NomePagto2 { get; set; }
        public string ValPagto2 { get; set; }      
        public string NomePagto3 { get; set; }
        public string ValPagto3 { get; set; }
        public string ValorTotal { get; set; }   
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }       
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }
        public int CodBenef { get; set; }
        public int CodOri { get; set; }
        public int CodPagto1 { get; set; }
        public int CodPagto2 { get; set; }
        public int CodPagto3 { get; set; }
        public int CodUserLanc { get; set; }
        public int CodUserAlt { get; set; }
        public int IdReceb { get; set; }            
    }
}

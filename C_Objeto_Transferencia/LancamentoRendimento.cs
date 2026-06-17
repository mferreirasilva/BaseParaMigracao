using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Objeto_Transferencia
{
    public class LancamentoRendimento
    {
        public int IdRend { get; set; }
        public DateTime DataReceb { get; set; }
        public string Benef { get; set; }
        public string Origem { get; set; }
        public string RendDesc { get; set; }
        public string NomePagto1 { get; set; }
        public string ValPagto1 { get; set; }
        public string NomePagto2 { get; set; }
        public string ValPagto2 { get; set; }
        public string NomePagto3 { get; set; }
        public string ValPagto3 { get; set; }
        public string ValorTotal { get; set; }
        public int CodUserLanc { get; set; }
        public string UserLanc { get; set; }
        public DateTime DataLanc { get; set; }
        public int CodUserAlt { get; set; }
        public string UserAlt { get; set; }
        public DateTime DataAlt { get; set; }



        public int SeqIdRend { get; set; }
        public int CodOri { get; set; }
        public int CodBenef { get; set; }
        //public int SeqIdRec { get; set; }
        public int IdReceb { get; set; }
        //public int LastRecor { get; set; }
        //public int SeqRecor { get; set; }
        //public string PagRecorPagto { get; set; }
        //public int SeqRecorPagto { get; set; }
        //public int SeqRecorExclusao { get; set; }
        public int IdRendPagto { get; set; }//Id despesa para inserção Pagamento, se utilizar o IdDesp o sistema identifica como alteração
        //public int QtdParc { get; set; }
        //public int NumParc { get; set; }
        //public int SeqParc { get; set; }
        public int CodPagto1 { get; set; }
        public int CodPagto2 { get; set; }
        public int CodPagto3 { get; set; }







    }

}

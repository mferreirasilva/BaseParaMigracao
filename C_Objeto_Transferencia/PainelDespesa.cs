using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Objeto_Transferencia
{
    public class PainelDespesa : LancamentoDespesa
    {
        public DateTime? DataIniDesp{ get; set; }
        public DateTime? DataFimDesp { get; set; }
        public DateTime? DataIniVenc { get; set; }
        public DateTime? DataFimVenc { get; set; }
        public DateTime? DataIniPagto { get; set; }
        public DateTime? DataFimPagto { get; set; }
        public string MesDesp { get; set; }
        public string MesVenc { get; set; }
        public string AnoDesp { get; set; }
        public int? CodPagto { get; set; }
        public string NomePagto { get; set; }
        public string TipoPagto { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Modelo
{
    public class LancamentoRendimento_M
    {
        private int id_rend;
        private DateTime data_receb;
        private string rend_desc;
        private int cod_benef;
        private string benef;
        private int cod_ori;
        private string origem;
        private int cod_user_lanc;
        private string user_lanc;
        private int seq_id_rend;
        private int seq_id_rend_receb;
        private DateTime data_lanc;
        private int cod_user_alt;
        private string user_alt;
        private DateTime data_alt;
      
        public int IdRend
        {
            get {return this.id_rend ;}
            set {this.id_rend = value ;}
        }
        
        public DateTime DataReceb
        {
            get { return this.data_receb; }
            set { this.data_receb = value; }
        }

        public string RendDesc
        {
            get { return this.rend_desc; }
            set { this.rend_desc = value; }
        }

        public int CodBenef
        {
            get { return this.cod_benef; }
            set { this.cod_benef = value; }
        }

        public string Benef
        {
            get { return this.benef; }
            set { this.benef = value; }
        }

        public int CodOri
        {
            get { return this.cod_ori; }
            set { this.cod_ori = value; }
        }

        public string Origem
        {
            get { return this.origem; }
            set { this.origem = value; }
        }

        public int SeqIdRend
        {
            get { return this.seq_id_rend; }
            set { this.seq_id_rend = value; }
        }

        public int SeqIdRendReceb
        {
            get { return this.seq_id_rend_receb; }
            set { this.seq_id_rend_receb = value; }
        }
          
        public int CodUserLanc
        {
            get { return this.cod_user_lanc; }
            set { this.cod_user_lanc = value; }
        }

        public string UserLanc
        {
            get { return this.user_lanc; }
            set { this.user_lanc = value; }
        }

        public DateTime DataLanc
        {
            get { return this.data_lanc; }
            set { this.data_lanc = value; }
        }

        public int CodUserAlt
        {
            get { return this.cod_user_alt; }
            set { this.cod_user_alt = value; }
        }

        public string UserAlt
        {
            get { return this.user_alt; }
            set { this.user_alt = value; }
        }

        public DateTime DataAlt
        {
            get { return this.data_alt; }
            set { this.data_alt = value; }
        }


    }
}

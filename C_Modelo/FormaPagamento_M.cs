using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Modelo
{
    public class FormaPagamento_M
    {
        private int Cod_Pagto;
        private string Nom_Pagto;
        private Boolean Tipo_Pagto;
        private int Cod_User_Lanc;
        public Boolean FP_Ativo;
        private string User_Lanc;
        private DateTime Data_Lanc;
        private int Cod_User_Alt;
        private string User_Alt;
        private DateTime Data_Alt;
        private int Id_Seq;

        public int CodPagto
        {
            get { return this.Cod_Pagto; }
            set { this.Cod_Pagto = value; }
        }

        public string NomPagto
        {            
            get { return this.Nom_Pagto; }
            set { this.Nom_Pagto = value; }
        }

        public Boolean TipoPagto
        {
            get { return this.Tipo_Pagto; }
            set { this.Tipo_Pagto = value; }
        }

        public Boolean Ativo
        {
            get { return this.FP_Ativo; }
            set { this.FP_Ativo = value; }
        }

        public int CodUserLanc
        {
            get { return this.Cod_User_Lanc; }
            set { this.Cod_User_Lanc = value; }
        }

        public string UserLanc
        {
            get { return this.User_Lanc; }
            set { this.User_Lanc = value; }
        }

        public DateTime DataLanc
        {
            get { return this.Data_Lanc; }
            set { this.Data_Lanc = value; }
        }

        public int CodUserAlt
        {
            get { return this.Cod_User_Alt; }
            set { this.Cod_User_Alt = value; }
        }

        public string UserAlt
        {
            get { return this.User_Alt; }
            set { this.User_Alt = value; }
        }

        public DateTime DataAlt
        {
            get { return this.Data_Alt; }
            set { this.Data_Alt = value; }
        }

        public int IdSeq
        {
            get { return this.Id_Seq; }
            set { this.Id_Seq = value; }
        }
    }
}

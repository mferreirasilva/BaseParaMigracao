using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Modelo
{
    public class Recebimento_M
    {
        private int id_receb;
        private int id_recebPagto;
        private int cod_pagto1;
        private string nome_pagto1;
        private string val_pagto1;
        private int cod_pagto2;
        private string nome_pagto2;
        private string val_pagto2;
        private int cod_pagto3;
        private string nome_pagto3;
        private string val_pagto3;
        private string valor_total;
        private int seq_id_receb;
        private int seq_id_rend_receb;

        public int IdReceb
        {
            get { return this.id_receb; }
            set { this.id_receb = value; }
        }

        public int IdRecebPagto
        {
            get { return this.id_recebPagto; }
            set { this.id_recebPagto = value; }
        }

        public int CodPagto1
        {
            get { return this.cod_pagto1; }
            set { this.cod_pagto1 = value; }
        }

        public string NomePagto1
        {
            get { return this.nome_pagto1; }
            set { this.nome_pagto1 = value; }
        }

        public string ValPagto1
        {
            get { return this.val_pagto1; }
            set { this.val_pagto1 = value; }
        }
        public int CodPagto2
        {
            get { return this.cod_pagto2; }
            set { this.cod_pagto2 = value; }
        }
        public string NomePagto2
        {
            get { return this.nome_pagto2; }
            set { this.nome_pagto2 = value; }
        }

        public string ValPagto2
        {
            get { return this.val_pagto2; }
            set { this.val_pagto2 = value; }
        }

        public int CodPagto3
        {
            get { return this.cod_pagto3; }
            set { this.cod_pagto3 = value; }
        }

        public string NomePagto3
        {
            get { return this.nome_pagto3; }
            set { this.nome_pagto3 = value; }
        }

        public string ValPagto3
        {
            get { return this.val_pagto3; }
            set { this.val_pagto3 = value; }
        }

        public string ValorTotal
        {
            get { return this.valor_total; }
            set { this.valor_total = value; }
        }

        public int SeqIdReceb
        {
            get { return this.seq_id_receb; }
            set { this.seq_id_receb = value; }
        }

        public int SeqIdRendReceb
        {
            get { return this.seq_id_rend_receb; }
            set { this.seq_id_rend_receb = value; }
        }
    }
}

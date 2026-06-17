using C_Objeto_Transferencia;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Acesso_a_Dados
{
    public class DBContext : DbContext
    {

        public DBContext()
                    : base(nameOrConnectionString: "MFCONTROL")
        {
        
        }
        public virtual DbSet<Unidade_Medida>  Unidade_Medidas { get; set; }
    }
}

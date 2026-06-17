using System;

namespace C_Objeto_Transferencia
{
    public class Usuario
    {
        public int IdUser { get; set; }
        public string NomeUser { get; set; }
        public string LoginUser { get; set; }
        public string SenhaUser { get; set; }
        public int CodPerfil { get; set; }
        public string Perfil { get; set; }
        public int CodEmpr { get; set; }
        public string AbrevEmpr { get; set; }
        public Boolean StatusUser { get; set; }
        public Boolean ResetUser { get; set; }
        public int IdSeqUser { get; set; }
        public int User_Lanc { get; set; }
        public DateTime Dt_Lanc { get; set; }
        public int User_Alt { get; set; }
        public DateTime Dt_Alt { get; set; }
    }
}

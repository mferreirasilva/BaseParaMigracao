using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace F_Aplicacao
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        /// 
        [STAThread]
        static void Main()
        {
            int chamadaExterna = 0;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLogin(chamadaExterna));
        }
                   }
}

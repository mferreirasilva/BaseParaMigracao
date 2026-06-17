using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace F_Aplicacao
{
    public class RemoveAcentuacao
    {
        public string RemoveAcentos(string texto)
        {


            string comAcentos = "ÄÅÁÂÀÃäáâàãÉÊËÈéêëèÍÎÏÌíîïìÖÓÔÒÕöóôòõÜÚÛüúûùÇç";
            string semAcentos = "AAAAAAaaaaaEEEEeeeeIIIIiiiiOOOOOoooooUUUuuuuCc";

            for (int i = 0; i < comAcentos.Length; i++)
            {
                texto = texto.Replace(comAcentos[i].ToString(), semAcentos[i].ToString());
            }
            return texto;



            //string novoTexto;
            //novoTexto = texto;


            ////Remove os acentos possíveis para a letra "A"...
            //novoTexto = texto.Replace("á", "a");
            //novoTexto = texto.Replace("à", "a");
            //novoTexto = texto.Replace("â", "a");
            //novoTexto = texto.Replace("ã", "a");
            //novoTexto = texto.Replace("ä", "a");

            //novoTexto = texto.Replace("Á", "A");
            //novoTexto = texto.Replace("À", "A");
            //novoTexto = texto.Replace("Â", "A");
            //novoTexto = texto.Replace("Ã", "A");
            //novoTexto = texto.Replace("Ä", "A");

            //return novoTexto;

            /*
    
               //Remove os acentos possíveis para a letra "E"...
               novoTexto = Replace(novoTexto, "é", "e")
               novoTexto = Replace(novoTexto, "è", "e")
               novoTexto = Replace(novoTexto, "ê", "e")
               novoTexto = Replace(novoTexto, "ë", "e")
    
               novoTexto = Replace(novoTexto, "É", "E")
               novoTexto = Replace(novoTexto, "È", "E")
               novoTexto = Replace(novoTexto, "Ê", "E")
               novoTexto = Replace(novoTexto, "Ë", "E")
    
    
               //Remove os acentos possíveis para a letra "I"...
               novoTexto = Replace(novoTexto, "í", "i")
               novoTexto = Replace(novoTexto, "ì", "i")
               novoTexto = Replace(novoTexto, "î", "i")
               novoTexto = Replace(novoTexto, "ï", "i")
    
               novoTexto = Replace(novoTexto, "Í", "I")
               novoTexto = Replace(novoTexto, "Ì", "I")
               novoTexto = Replace(novoTexto, "Î", "I")
               novoTexto = Replace(novoTexto, "Ï", "I")
    
               //Remove os acentos possíveis para a letra "O"...
               novoTexto = Replace(novoTexto, "ó", "o")
               novoTexto = Replace(novoTexto, "ò", "o")
               novoTexto = Replace(novoTexto, "ô", "o")
               novoTexto = Replace(novoTexto, "ö", "o")
    
               novoTexto = Replace(novoTexto, "Ó", "O")
               novoTexto = Replace(novoTexto, "Ò", "O")
               novoTexto = Replace(novoTexto, "Ô", "O")
               novoTexto = Replace(novoTexto, "Ö", "O")
    
               //Remove os acentos possíveis para a letra "U"...
               novoTexto = Replace(novoTexto, "ú", "u")
               novoTexto = Replace(novoTexto, "ù", "u")
               novoTexto = Replace(novoTexto, "û", "u")
               novoTexto = Replace(novoTexto, "ü", "u")
        
               novoTexto = Replace(novoTexto, "Ú", "u")
               novoTexto = Replace(novoTexto, "Ù", "E")
               novoTexto = Replace(novoTexto, "Û", "E")
               novoTexto = Replace(novoTexto, "Ü", "E")
    
               //Devolve textos sem os acentos e caracteres especiais
              // REMOVERACENTOS = novoTexto

             */
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidarCnpjAlfanumerico.Common
{
    public class ValidaCnpj
    {

        public static bool Validar(string cnpj)
        {
            try
            {
                string cnpjBase = SomenteAlfanumerico(cnpj.ToUpper()); //Tratar cnpj

                if (cnpjBase.Length != 14) return false;

                //Validar 1º DV
                if (CalculaDv(cnpjBase.Substring(0, 12)) != cnpjBase.Substring(12, 1)) return false;

                //Validar 2º DV
                if (CalculaDv(cnpjBase.Substring(0, 13)) != cnpjBase.Substring(13, 1)) return false;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        private static string CalculaDv(string txt)
        {
            int[] Pesos;

            int Resto = 0;
            int Valor;
            int Dig;

            long Soma = 0;

            if (txt.Length == 12)
            {
                Pesos = new int[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2, };
            }
            else
            {
                Pesos = new int[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            }

            for (int i = 0; i < txt.Length; i++)
            {
                char c = txt[i];

                Valor = CharToValor(c);

                Soma = Soma + (Valor * Pesos[i]);

            }

            Resto = (int)(Soma % 11);

            if (Resto < 2) Dig = 0;
            else Dig = 11 - Resto;

            return Dig.ToString();
        }

        private static int CharToValor(char str_Char)
        {
            // Número
            if (char.IsDigit(str_Char))
            {
                return str_Char - '0';
            }

            // Letra
            if (char.IsLetter(str_Char))
            {
                return char.ToUpper(str_Char) - 48;
            }

            return 0;
        }

        private static string SomenteAlfanumerico(string texto)
        {
            return new string(texto.Where(char.IsLetterOrDigit).ToArray());
        }

    }
}

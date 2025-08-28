using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Operacoes
{
    internal static class Calculadora
    {
        public static double Calcular(double numero1, double numero2, char operacao)
        {
            double resultado = 0.0;

            switch (operacao)
            {
                case '+':
                    resultado = numero1 + numero2;
                    break;

                case '-':
                    resultado = numero1 - numero2;
                    break;

                case '/':
                    if (numero2 == 0) resultado = 0.0;
                    else resultado = numero1 / numero2;
                    break;

                default:
                    resultado = 0.0;
                    break;
            }

            return resultado;
        }
    }
}

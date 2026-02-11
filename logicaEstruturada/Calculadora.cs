using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicaEstruturada
{
    internal class Calculadora
    {

        public static void Executar()
        {
            double num1, num2, num3;
            Console.WriteLine("Digite o primeiro número: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            
            Console.WriteLine("Digite o operador (+ = 1, - = 2, * = 3, / = 4): ");
            num3 = Convert.ToInt32(Console.ReadLine());
            while (num3 < 1 || num3 > 4)
            {
                Console.WriteLine("Número inválido, digite um número entre 1 e 4.");
                num3 = Convert.ToInt32(Console.ReadLine());
                
            }

            Console.WriteLine("Digite o segundo número: ");
            num2 = Convert.ToInt32(Console.ReadLine());


            switch (num3)
            {
                case 1:
                    num3 = num1 + num2;
                    Console.WriteLine("O resultado é: " + num3);
                    break;
                case 2:
                    num3 = num1 - num2;
                    Console.WriteLine("O resultado é: " + num3);
                    break;
                case 3:
                    num3 = num1 * num2;
                    Console.WriteLine("O resultado é: " + num3);
                    break;
                case 4:

                    if (num2 == 0)
                    {
                        Console.WriteLine("Erro: Divisão por zero não é permitida.");
                        return;
                    }
                    else
                        num3 = num1 / num2;
                    Console.WriteLine("O resultado é: " + num3);
                    break;
                default:
                    break;
            }
        }
    }
}
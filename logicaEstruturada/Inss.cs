using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicaEstruturada
{
    internal class Inss
    {
        public static void Executar()
        {
            string nome, cargo;
            double salario, desconto, inss1 = 0.075, inss2 = 0.095, inss3 = 0.12, inss4 = 0.14, inss5 = 1200;



            Console.WriteLine("Digite o nome do funcionário: ");
            nome = Console.ReadLine();
            Console.WriteLine("Digite o cargo do funcionário: ");
            cargo = Console.ReadLine();
            Console.WriteLine("Digite o valor do salário: ");
            salario = double.Parse(Console.ReadLine());

            if (salario <= 1621)
            {
                desconto = salario * inss1;
            }
            else if (salario > 1621 && salario <= 2902.84)
            {
                desconto = salario * inss2;
            }
            else if (salario > 2902.84 && salario <= 4354.27)
            {
                desconto = salario * inss3;
            }
            else if (salario > 4354.27 && salario <= 8475.55)
            {
                desconto = salario * inss4;
            }

            else
            {
                desconto = inss5;


            }
            salario = salario - desconto;
            Console.WriteLine("O funcionário " + nome + " que exerce o cargo de " + cargo + " tem um salário de R$" + salario + " no qual foi descontado R$" + desconto + " do INSS");
        }


    }
}

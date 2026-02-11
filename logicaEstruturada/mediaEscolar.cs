using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logicaEstruturada
{
    internal class mediaEscolar
    {
        public static void Executar()
        {
            string nome, materia, novoaluno = "sim", SIM = "sim", NAO = "nao", resp;
            double nota1, nota2, nota3, nota4, media;

            while (novoaluno == SIM)
            {
                Console.WriteLine("Digite o nome do aluno: ");
                nome = Console.ReadLine();
                Console.WriteLine("Digite a matéria: ");
                materia = Console.ReadLine();

                Console.WriteLine("Digite a primeira nota: ");
                nota1 = Convert.ToDouble(Console.ReadLine());

                while (nota1 < 0.0 || nota1 > 10.0)
                {
                    Console.WriteLine("Nota inválida!");
                    Console.WriteLine("Digite a primeira nota: ");
                    nota1 = Convert.ToDouble(Console.ReadLine());
                }
                Console.WriteLine("Digite a segunda nota: ");
                nota2 = Convert.ToDouble(Console.ReadLine());

                while (nota2 < 0.0 || nota2 > 10.0)
                {
                    Console.WriteLine("Nota inválida!");
                    Console.WriteLine("Digite a segunda nota: ");
                    nota2 = Convert.ToDouble(Console.ReadLine());
                }

                Console.WriteLine("Digite a terceira nota: ");
                nota3 = Convert.ToDouble(Console.ReadLine());

                while (nota3 < 0.0 || nota3 > 10.0)
                {
                    Console.WriteLine("Nota inválida!");
                    Console.WriteLine("Digite a terceira nota: ");
                    nota3 = Convert.ToDouble(Console.ReadLine());
                }

                Console.WriteLine("Digite a quarta nota: ");
                nota4 = Convert.ToDouble(Console.ReadLine());
                while (nota4 < 0.0 || nota4 > 10.0)
                {
                    Console.WriteLine("Nota inválida!");
                    Console.WriteLine("Digite a quarta nota: ");
                    nota4 = Convert.ToDouble(Console.ReadLine());
                }


                media = (nota1 + nota2 + nota3 + nota4) / 4;
                if (media >= 6)
                { resp = "Aprovado"; }

                else if (media >= 4)
                { resp = "Recuperação"; }

                else
                {
                    resp = "Reprovado";
                }




                Console.WriteLine("A média do aluno " + nome + " na materia " + materia + " é: " + media + ", Ele está " + resp);
                Console.WriteLine("Deseja cadastrar um novo aluno? (sim/nao)");
                novoaluno = Console.ReadLine().ToLower();

                do
                {
                        if (novoaluno != SIM && novoaluno != NAO)

                    {
                        Console.WriteLine("Resposta inválida!");
                        Console.WriteLine("Deseja cadastrar um novo aluno? (sim/nao)");
                        novoaluno = Console.ReadLine().ToLower();
                    }
                    } while (novoaluno != SIM && novoaluno != NAO);








            }
        }
    }
}
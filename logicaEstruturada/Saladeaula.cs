using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace logicaEstruturada
{
    internal class Saladeaula
    {
        public static void Executar()
        {
            int i = 0;

            string[,] matrizEscola = new string[5, 3];
            string nome = matrizEscola[i,0], materia = matrizEscola[i,1], professor = matrizEscola[i,2] ;


         for (i = 0; i < 5; i++)
            {
                Console.WriteLine($"Digite o nome do {i + 1}° registro: ");
                matrizEscola[i,0] = (Console.ReadLine());
                Console.WriteLine($"Digite a matéria do {i + 1}° registro: ");
                matrizEscola[i,1] = (Console.ReadLine());
                Console.WriteLine($"Digite o nome do professor do {i + 1}° registro: ");
                matrizEscola[i,2] = (Console.ReadLine());




            }
            Console.WriteLine("Registro escolar: ");
            for (i = 0; i < 5; i++)
            {
                Console.WriteLine($"Nome: {matrizEscola[i,0]} - Matéria: {matrizEscola[i,1]} - Professor: {matrizEscola[i,2]}");
            }


        }
    }
}

using System;


namespace logicaEstruturada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao;
            Console.WriteLine("Escolha uma opção: ");
            Console.WriteLine("1 - Média Escolar\n2 - Calculadora\n3 - Inss\n");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    mediaEscolar.Executar();
                    break;
                case 2:
                    Calculadora.Executar();
                    break;
                case 3: 
                    Inss.Executar();
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
        }
    }
}
